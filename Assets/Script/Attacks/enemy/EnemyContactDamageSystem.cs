using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(ServerGameplayFixedGroup))]
public partial struct EnemyContactDamageSystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<BeginSimulationEntityCommandBufferSystem.Singleton>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        float deltaTime = SystemAPI.Time.DeltaTime;

        var ecb = SystemAPI
            .GetSingleton<BeginSimulationEntityCommandBufferSystem.Singleton>()
            .CreateCommandBuffer(state.WorldUnmanaged);

        foreach (var cooldown in SystemAPI.Query<RefRW<PlayerDamageCooldown>>())
        {
            if (cooldown.ValueRO.TimeLeft > 0f)
            {
                cooldown.ValueRW.TimeLeft -= deltaTime;

                if (cooldown.ValueRO.TimeLeft < 0f)
                    cooldown.ValueRW.TimeLeft = 0f;
            }
        }

        foreach (var (playerTransform, playerHurtBox, playerCooldown, playerEntity)
                 in SystemAPI.Query<
                         RefRO<LocalTransform>,
                         RefRO<HurtBox>,
                         RefRW<PlayerDamageCooldown>>()
                     .WithAll<GameplayPlayerTag>()
                     .WithEntityAccess())
        {
            if (playerCooldown.ValueRO.TimeLeft > 0f)
                continue;

            float3 playerCenter = playerTransform.ValueRO.Position + playerHurtBox.ValueRO.Offset;
            float2 playerSize = playerHurtBox.ValueRO.Size;

            foreach (var (enemyTransform, enemyHurtBox, contactDamage, enemyEntity)
         in SystemAPI.Query<
                 RefRO<LocalTransform>,
                 RefRO<HurtBox>,
                 RefRO<ContactDamage>>()
             .WithAll<EnemyTag>()
             .WithEntityAccess())
            {
                float3 enemyCenter = enemyTransform.ValueRO.Position + enemyHurtBox.ValueRO.Offset;
                float2 enemySize = enemyHurtBox.ValueRO.Size;

                if (!IsOverlappingXZ(playerCenter, playerSize, enemyCenter, enemySize))
                    continue;

                Entity damageEvent = ecb.CreateEntity();

                ecb.AddComponent(damageEvent, new PendingDamageEvent
                {
                    Source = enemyEntity,
                    Target = playerEntity,

                    Damage = contactDamage.ValueRO.Value,

                    CritChance = 0f,
                    CritMultiplier = 1f,

                    IsCritical = false
                });

                playerCooldown.ValueRW.TimeLeft = playerCooldown.ValueRO.Duration;

                break;
            }
        }
    }

    private static bool IsOverlappingXZ(float3 aCenter, float2 aSize, float3 bCenter, float2 bSize)
    {
        float2 aHalf = aSize * 0.5f;
        float2 bHalf = bSize * 0.5f;

        float2 aMin = new float2(aCenter.x - aHalf.x, aCenter.z - aHalf.y);
        float2 aMax = new float2(aCenter.x + aHalf.x, aCenter.z + aHalf.y);

        float2 bMin = new float2(bCenter.x - bHalf.x, bCenter.z - bHalf.y);
        float2 bMax = new float2(bCenter.x + bHalf.x, bCenter.z + bHalf.y);

        return aMin.x <= bMax.x &&
               aMax.x >= bMin.x &&
               aMin.y <= bMax.y &&
               aMax.y >= bMin.y;
    }
}