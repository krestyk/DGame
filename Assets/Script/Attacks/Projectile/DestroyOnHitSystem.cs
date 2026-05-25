using Unity.Burst;
using Unity.Collections;
using Unity.Entities;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateAfter(typeof(ProjectileDamageOnHitSystem))]
[UpdateInGroup(typeof(ServerGameplayFixedGroup))]
public partial struct DestroyOnHitSystem : ISystem
{
    private ComponentLookup<DestroyOnHit> _destroyOnHitLookup;

    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<BeginSimulationEntityCommandBufferSystem.Singleton>();

        var query = new EntityQueryBuilder(Allocator.Temp)
            .WithAll<ProjectileHitEvent>()
            .Build(ref state);

        state.RequireForUpdate(query);

        _destroyOnHitLookup = state.GetComponentLookup<DestroyOnHit>(true);
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        _destroyOnHitLookup.Update(ref state);

        var ecb = SystemAPI
            .GetSingleton<BeginSimulationEntityCommandBufferSystem.Singleton>()
            .CreateCommandBuffer(state.WorldUnmanaged);

        foreach (var hitEvent in SystemAPI.Query<RefRO<ProjectileHitEvent>>())
        {
            Entity projectile = hitEvent.ValueRO.Projectile;

            if (_destroyOnHitLookup.HasComponent(projectile))
            {
                ecb.DestroyEntity(projectile);
            }
        }
    }
}