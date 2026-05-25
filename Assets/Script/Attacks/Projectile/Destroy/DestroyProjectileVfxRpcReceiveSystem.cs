using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.NetCode;

[WorldSystemFilter(WorldSystemFilterFlags.ClientSimulation)]
public partial struct DestroyProjectileVfxRpcReceiveSystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<BeginSimulationEntityCommandBufferSystem.Singleton>();

        var query = new EntityQueryBuilder(Allocator.Temp)
            .WithAll<DestroyProjectileVfxRpc, ReceiveRpcCommandRequest>()
            .Build(ref state);

        state.RequireForUpdate(query);
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        var ecb = SystemAPI
            .GetSingleton<BeginSimulationEntityCommandBufferSystem.Singleton>()
            .CreateCommandBuffer(state.WorldUnmanaged);

        foreach (var (rpc, rpcEntity) in SystemAPI
                     .Query<RefRO<DestroyProjectileVfxRpc>>()
                     .WithAll<ReceiveRpcCommandRequest>()
                     .WithEntityAccess())
        {
            int visualId = rpc.ValueRO.VisualId;

            foreach (var (projectileVisualId, visualEntity) in SystemAPI
                         .Query<RefRO<ProjectileVisualId>>()
                         .WithAll<VisualProjectileTag>()
                         .WithEntityAccess())
            {
                if (projectileVisualId.ValueRO.Value != visualId)
                    continue;

                ecb.DestroyEntity(visualEntity);
                break;
            }

            ecb.DestroyEntity(rpcEntity);
        }
    }
}