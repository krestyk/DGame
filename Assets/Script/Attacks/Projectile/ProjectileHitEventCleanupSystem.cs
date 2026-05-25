using Unity.Burst;
using Unity.Collections;
using Unity.Entities;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateAfter(typeof(DestroyOnHitSystem))]
[UpdateInGroup(typeof(ServerGameplayFixedGroup))]
public partial struct ProjectileHitEventCleanupSystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<BeginSimulationEntityCommandBufferSystem.Singleton>();

        var query = new EntityQueryBuilder(Allocator.Temp)
            .WithAll<ProjectileHitEvent>()
            .Build(ref state);

        state.RequireForUpdate(query);
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        var ecb = SystemAPI
            .GetSingleton<BeginSimulationEntityCommandBufferSystem.Singleton>()
            .CreateCommandBuffer(state.WorldUnmanaged);

        foreach (var (_, eventEntity) in SystemAPI
                     .Query<RefRO<ProjectileHitEvent>>()
                     .WithEntityAccess())
        {
            ecb.DestroyEntity(eventEntity);
        }
    }
}