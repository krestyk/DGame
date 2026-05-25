using Unity.Burst;
using Unity.Collections;
using Unity.Entities;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(ServerGameplayFixedGroup))]
[UpdateAfter(typeof(ProjectileAttackBuildSystem))]
[UpdateBefore(typeof(ProjectileFinalizeSystem))]
public partial struct BuildDamageBonusApplySystem : ISystem
{
    private ComponentLookup<DamageBonus> _damageBonusLookup;

    public void OnCreate(ref SystemState state)
    {
        EntityQuery query = new EntityQueryBuilder(Allocator.Temp)
            .WithAll<BuildSource, BuildDamage>()
            .Build(ref state);

        state.RequireForUpdate(query);

        _damageBonusLookup = state.GetComponentLookup<DamageBonus>(true);
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        _damageBonusLookup.Update(ref state);

        foreach (var (source, damage) in SystemAPI
                     .Query<RefRO<BuildSource>, RefRW<BuildDamage>>())
        {
            Entity sourceEntity = source.ValueRO.Value;

            if (!_damageBonusLookup.HasComponent(sourceEntity))
                continue;
            // Primenyaem bonus urona do sozdaniya realnoy puli
            DamageBonus bonus = _damageBonusLookup[sourceEntity];

            damage.ValueRW.Value =
                (damage.ValueRO.Value + bonus.Flat) * (1f + bonus.Percent);
        }
    }
}