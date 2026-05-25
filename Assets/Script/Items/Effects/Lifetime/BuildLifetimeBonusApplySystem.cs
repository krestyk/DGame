using Unity.Burst;
using Unity.Collections;
using Unity.Entities;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(ServerGameplayFixedGroup))]
[UpdateAfter(typeof(BuildProjectileSpeedBonusApplySystem))]
public partial struct BuildLifetimeBonusApplySystem : ISystem
{
    private ComponentLookup<LifetimeBonus> _lifetimeBonusLookup;

    public void OnCreate(ref SystemState state)
    {
        EntityQuery query = new EntityQueryBuilder(Allocator.Temp)
            .WithAll<ProjectileBuild>()
            .WithAll<BuildSource>()
            .WithAll<BuildLifetime>()
            .Build(ref state);

        state.RequireForUpdate(query);

        _lifetimeBonusLookup = state.GetComponentLookup<LifetimeBonus>(true);
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        _lifetimeBonusLookup.Update(ref state);

        foreach (var (source, lifetime) in SystemAPI
                     .Query<RefRO<BuildSource>, RefRW<BuildLifetime>>()
                     .WithAll<ProjectileBuild>())
        {
            Entity sourceEntity = source.ValueRO.Value;

            if (!_lifetimeBonusLookup.HasComponent(sourceEntity))
                continue;
            // Primenyaem bonus vremeni zhizni puli
            LifetimeBonus bonus = _lifetimeBonusLookup[sourceEntity];

            lifetime.ValueRW.Value =
                (lifetime.ValueRO.Value + bonus.Flat) * (1f + bonus.Percent);
        }
    }
}