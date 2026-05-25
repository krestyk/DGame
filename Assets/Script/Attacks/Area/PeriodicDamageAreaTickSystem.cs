using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(ServerGameplayFixedGroup))]
[UpdateBefore(typeof(DamageSystem))]
public partial struct PeriodicDamageAreaTickSystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<BeginSimulationEntityCommandBufferSystem.Singleton>();

        EntityQuery query = new EntityQueryBuilder(Allocator.Temp)
            .WithAll<PeriodicDamageArea, LocalTransform>()
            .Build(ref state);

        state.RequireForUpdate(query);
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        float deltaTime = SystemAPI.Time.DeltaTime;

        EntityCommandBuffer ecb = SystemAPI
            .GetSingleton<BeginSimulationEntityCommandBufferSystem.Singleton>()
            .CreateCommandBuffer(state.WorldUnmanaged);

        foreach ((RefRW<PeriodicDamageArea> area, RefRO<LocalTransform> areaTransform) in SystemAPI
                     .Query<RefRW<PeriodicDamageArea>, RefRO<LocalTransform>>())
        {
            area.ValueRW.TickTimer -= deltaTime;

            if (area.ValueRO.TickTimer > 0f)
                continue;

            area.ValueRW.TickTimer = area.ValueRO.TickInterval;

            float3 areaPosition = areaTransform.ValueRO.Position;
            float2 areaXZ = new float2(areaPosition.x, areaPosition.z);

            float radiusSq = area.ValueRO.Radius * area.ValueRO.Radius;

            foreach ((RefRO<LocalTransform> enemyTransform, Entity enemyEntity) in SystemAPI
                         .Query<RefRO<LocalTransform>>()
                         .WithAll<EnemyTag, Health>()
                         .WithNone<DeathTag>()
                         .WithEntityAccess())
            {
                float3 enemyPosition = enemyTransform.ValueRO.Position;
                float2 enemyXZ = new float2(enemyPosition.x, enemyPosition.z);

                float distanceSq = math.lengthsq(enemyXZ - areaXZ);

                if (distanceSq > radiusSq)
                    continue;

                Entity damageEventEntity = ecb.CreateEntity();

                ecb.AddComponent(damageEventEntity, new DamageEvent
                {
                    Source = area.ValueRO.Source,
                    Target = enemyEntity,
                    Damage = area.ValueRO.DamagePerTick
                });
            }
        }
    }
}