using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(ServerGameplayFixedGroup))]
[UpdateAfter(typeof(BuildLifetimeBonusApplySystem))]
[UpdateBefore(typeof(ProjectileFinalizeSystem))]
public partial struct BuildCritBonusApplySystem : ISystem
{
    private ComponentLookup<CritBonus> _critBonusLookup;

    public void OnCreate(ref SystemState state)
    {
        EntityQuery query = new EntityQueryBuilder(Allocator.Temp)
            .WithAll<ProjectileBuild>()
            .WithAll<BuildSource>()
            .WithAll<BuildCrit>()
            .Build(ref state);

        state.RequireForUpdate(query);

        _critBonusLookup = state.GetComponentLookup<CritBonus>(true);
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        _critBonusLookup.Update(ref state);

        foreach (var (source, crit) in SystemAPI
                     .Query<RefRO<BuildSource>, RefRW<BuildCrit>>()
                     .WithAll<ProjectileBuild>())
        {
            Entity sourceEntity = source.ValueRO.Value;

            if (!_critBonusLookup.HasComponent(sourceEntity))
                continue;

            CritBonus bonus = _critBonusLookup[sourceEntity];

            // Dobavlyaem shans i silu kriticheskogo udara
            crit.ValueRW.Chance += bonus.Chance;
            crit.ValueRW.Multiplier += bonus.Multiplier;

            crit.ValueRW.Chance = math.min(crit.ValueRW.Chance, 1f);
            crit.ValueRW.Multiplier = math.max(1f, crit.ValueRW.Multiplier);
        }
    }
}