using Unity.Burst;
using Unity.Collections;
using Unity.Entities;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(ServerGameplayFixedGroup))]
public partial struct ProjectileDamageOnHitSystem : ISystem
{
    private ComponentLookup<ProjectileDamage> _damageLookup;
    private ComponentLookup<ProjectileCrit> _critLookup;

    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<BeginSimulationEntityCommandBufferSystem.Singleton>();

        EntityQuery query = new EntityQueryBuilder(Allocator.Temp)
            .WithAll<ProjectileHitEvent>()
            .Build(ref state);

        state.RequireForUpdate(query);

        _damageLookup = state.GetComponentLookup<ProjectileDamage>(true);
        _critLookup = state.GetComponentLookup<ProjectileCrit>(true);
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        _damageLookup.Update(ref state);
        _critLookup.Update(ref state);

        EntityCommandBuffer ecb = SystemAPI
            .GetSingleton<BeginSimulationEntityCommandBufferSystem.Singleton>()
            .CreateCommandBuffer(state.WorldUnmanaged);

        foreach (RefRO<ProjectileHitEvent> hitEvent in SystemAPI.Query<RefRO<ProjectileHitEvent>>())
        {
            Entity projectile = hitEvent.ValueRO.Projectile;

            if (!_damageLookup.HasComponent(projectile))
                continue;

            float damage = _damageLookup[projectile].Value;

            float critChance = 0f;
            float critMultiplier = 1f;

            if (_critLookup.HasComponent(projectile))
            {
                ProjectileCrit crit = _critLookup[projectile];

                critChance = crit.Chance;
                critMultiplier = crit.Multiplier;
            }

            Entity pendingDamageEvent = ecb.CreateEntity();

            ecb.AddComponent(pendingDamageEvent, new PendingDamageEvent
            {
                Source = hitEvent.ValueRO.Source,
                Target = hitEvent.ValueRO.Target,

                Damage = damage,

                CritChance = critChance,
                CritMultiplier = critMultiplier
            });
        }
    }
}