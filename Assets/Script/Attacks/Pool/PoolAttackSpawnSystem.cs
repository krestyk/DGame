using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(ServerGameplayFixedGroup))]
[UpdateAfter(typeof(AttackRouterSystem))]
public partial struct PoolAttackSpawnSystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<BeginSimulationEntityCommandBufferSystem.Singleton>();
        state.RequireForUpdate<PoolAttackElement>();

        EntityQuery query = new EntityQueryBuilder(Allocator.Temp)
            .WithAll<PoolAttackRequest>()
            .Build(ref state);

        state.RequireForUpdate(query);
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        EntityCommandBuffer ecb = SystemAPI
            .GetSingleton<BeginSimulationEntityCommandBufferSystem.Singleton>()
            .CreateCommandBuffer(state.WorldUnmanaged);

        DynamicBuffer<PoolAttackElement> poolAttacks =
            SystemAPI.GetSingletonBuffer<PoolAttackElement>(true);

        foreach (var (request, requestEntity) in SystemAPI
                     .Query<RefRO<PoolAttackRequest>>()
                     .WithEntityAccess())
        {
            Entity source = request.ValueRO.Source;
            int attackId = request.ValueRO.AttackId;

            if (!SystemAPI.HasComponent<LocalTransform>(source))
            {
                ecb.DestroyEntity(requestEntity);
                continue;
            }

            if (!TryFindPoolAttack(poolAttacks, attackId, out PoolAttackElement poolData))
            {
                ecb.DestroyEntity(requestEntity);
                continue;
            }

            LocalTransform sourceTransform = SystemAPI.GetComponent<LocalTransform>(source);

            float3 playerPosition = sourceTransform.Position;
            float3 requestedTarget = request.ValueRO.TargetPosition;

            requestedTarget.y = playerPosition.y;

            float3 toTarget = requestedTarget - playerPosition;
            toTarget.y = 0f;

            float distanceToTarget = math.length(toTarget);

            if (distanceToTarget < 0.001f)
            {
                float2 aim = math.normalizesafe(request.ValueRO.Aim, new float2(1f, 0f));
                toTarget = new float3(aim.x, 0f, aim.y);
                distanceToTarget = 1f;
            }

            float3 direction = toTarget / distanceToTarget;

            float clampedDistance = math.min(distanceToTarget, poolData.Range);

            float3 targetPosition = playerPosition + direction * clampedDistance;
            targetPosition.y = playerPosition.y;

            float3 startPosition = playerPosition + new float3(0f, 1.2f, 0f);

            float safeSpeed = math.max(0.01f, poolData.BottleFlightSpeed);
            float fallDuration = clampedDistance / safeSpeed;

            Entity fallingEntity = ecb.CreateEntity();

            ecb.AddComponent(fallingEntity, new FallingPoolAttack
            {
                Source = source,
                AttackId = attackId,

                StartPosition = startPosition,
                TargetPosition = targetPosition,

                FallTimer = 0f,
                FallDuration = fallDuration
            });

            ecb.DestroyEntity(requestEntity);
        }
    }

    private static bool TryFindPoolAttack(
        DynamicBuffer<PoolAttackElement> poolAttacks,
        int attackId,
        out PoolAttackElement result)
    {
        for (int i = 0; i < poolAttacks.Length; i++)
        {
            PoolAttackElement attack = poolAttacks[i];

            if (attack.AttackId != attackId)
                continue;

            result = attack;
            return true;
        }

        result = default;
        return false;
    }
}