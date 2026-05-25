using Unity.Burst;
using Unity.Collections;
using Unity.Entities;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(ServerGameplayFixedGroup))]
[UpdateAfter(typeof(BuildDamageBonusApplySystem))]
public partial struct BuildProjectileSpeedBonusApplySystem : ISystem
{
    private ComponentLookup<ProjectileSpeedBonus> _speedBonusLookup;

    public void OnCreate(ref SystemState state)
    {
        EntityQuery query = new EntityQueryBuilder(Allocator.Temp)
            .WithAll<ProjectileBuild>()
            .WithAll<BuildSource>()
            .WithAll<BuildSpeed>()
            .Build(ref state);

        state.RequireForUpdate(query);

        _speedBonusLookup = state.GetComponentLookup<ProjectileSpeedBonus>(true);
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        _speedBonusLookup.Update(ref state);

        foreach (var (source, speed) in SystemAPI
                     .Query<RefRO<BuildSource>, RefRW<BuildSpeed>>()
                     .WithAll<ProjectileBuild>())
        {
            Entity sourceEntity = source.ValueRO.Value;

            if (!_speedBonusLookup.HasComponent(sourceEntity))
                continue;

            ProjectileSpeedBonus bonus = _speedBonusLookup[sourceEntity];

            speed.ValueRW.Value =
                (speed.ValueRO.Value + bonus.Flat) * (1f + bonus.Percent);
        }
    }
}