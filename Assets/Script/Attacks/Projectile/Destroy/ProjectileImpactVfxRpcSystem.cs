using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.NetCode;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(ServerGameplayFixedGroup))]
[UpdateAfter(typeof(ProjectileHitSystem))]
[UpdateBefore(typeof(DestroyOnHitSystem))]
public partial struct ProjectileImpactVfxRpcSystem : ISystem
{
    private ComponentLookup<ProjectileVisualId> _visualIdLookup;

    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<BeginSimulationEntityCommandBufferSystem.Singleton>();

        var query = new EntityQueryBuilder(Allocator.Temp)
            .WithAll<ProjectileHitEvent>()
            .Build(ref state);

        state.RequireForUpdate(query);

        _visualIdLookup = state.GetComponentLookup<ProjectileVisualId>(true);
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        _visualIdLookup.Update(ref state);

        var ecb = SystemAPI
            .GetSingleton<BeginSimulationEntityCommandBufferSystem.Singleton>()
            .CreateCommandBuffer(state.WorldUnmanaged);

        foreach (var hitEvent in SystemAPI.Query<RefRO<ProjectileHitEvent>>())
        {
            Entity projectile = hitEvent.ValueRO.Projectile;

            if (!_visualIdLookup.HasComponent(projectile))
                continue;

            int visualId = _visualIdLookup[projectile].Value;

            foreach (var (_, connectionEntity) in SystemAPI
                         .Query<RefRO<NetworkStreamInGame>>()
                         .WithEntityAccess())
            {
                Entity rpcEntity = ecb.CreateEntity();

                ecb.AddComponent(rpcEntity, new DestroyProjectileVfxRpc
                {
                    VisualId = visualId
                });

                ecb.AddComponent(rpcEntity, new SendRpcCommandRequest
                {
                    TargetConnection = connectionEntity
                });
            }
        }
    }
}