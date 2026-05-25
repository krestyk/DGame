using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;
using Unity.Transforms;

[WorldSystemFilter(WorldSystemFilterFlags.ClientSimulation)]
public partial struct ClientAttackVfxRpcReceiveSystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<BeginSimulationEntityCommandBufferSystem.Singleton>();
        state.RequireForUpdate<GamePrefabRegistry>();

        EntityQuery query = new EntityQueryBuilder(Allocator.Temp)
            .WithAll<AttackVfxRpc, ReceiveRpcCommandRequest>()
            .Build(ref state);

        state.RequireForUpdate(query);
    }

    public void OnUpdate(ref SystemState state)
    {
        GamePrefabRegistry prefabs = SystemAPI.GetSingleton<GamePrefabRegistry>();
        Entity prefab = prefabs.VisualProjectilePrefab;

        EntityCommandBuffer ecb = new EntityCommandBuffer(Allocator.Temp);

        LocalTransform prefabTransform = SystemAPI.GetComponent<LocalTransform>(prefab);

        foreach (var (rpc, rpcEntity) in SystemAPI
                     .Query<RefRO<AttackVfxRpc>>()
                     .WithAll<ReceiveRpcCommandRequest>()
                     .WithEntityAccess())
        {
            float2 aim2 = math.normalizesafe(rpc.ValueRO.Aim, new float2(1f, 0f));

            float3 direction = math.normalizesafe(
                new float3(aim2.x, 0f, aim2.y),
                new float3(1f, 0f, 0f)
            );

            Entity visual = ecb.Instantiate(prefab);

            quaternion lookRotation = quaternion.LookRotationSafe(direction, math.up());

            quaternion finalRotation = math.mul(
                lookRotation,
                prefabTransform.Rotation
            );

            ecb.SetComponent(visual, new LocalTransform
            {
                Position = rpc.ValueRO.Position,
                Rotation = finalRotation,
                Scale = prefabTransform.Scale
            });

            ecb.AddComponent<VisualProjectileTag>(visual);

            ecb.AddComponent(visual, new VisualProjectileVelocity
            {
                Value = direction * rpc.ValueRO.Speed
            });

            ecb.AddComponent(visual, new VisualProjectileLifetime
            {
                Value = rpc.ValueRO.Lifetime
            });

            ecb.AddComponent(visual, new ProjectileVisualId
            {
                Value = rpc.ValueRO.VisualId
            });

            ecb.DestroyEntity(rpcEntity);
        }

        ecb.Playback(state.EntityManager);
        ecb.Dispose();
    }
}