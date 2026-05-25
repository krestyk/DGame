using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(ServerGameplayFixedGroup))]
[UpdateBefore(typeof(FinalizeDamageSystem))]
public partial struct CriticalDamageSystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        EntityQuery query = new EntityQueryBuilder(Allocator.Temp)
            .WithAll<PendingDamageEvent>()
            .Build(ref state);

        state.RequireForUpdate(query);
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        uint seed = (uint)(SystemAPI.Time.ElapsedTime * 100000.0) + 1u;
        Random random = new Random(seed);

        foreach (RefRW<PendingDamageEvent> damageEvent in SystemAPI.Query<RefRW<PendingDamageEvent>>())
        {
            float chance = math.saturate(damageEvent.ValueRO.CritChance);
            float multiplier = math.max(1f, damageEvent.ValueRO.CritMultiplier);

            if (random.NextFloat() > chance)
                continue;

            damageEvent.ValueRW.Damage *= multiplier;
            damageEvent.ValueRW.IsCritical = true;
        }
    }
}