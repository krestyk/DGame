using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(ServerGameplayFixedGroup))]
public partial struct EnemyWanderSystem : ISystem
{
    private Random _random;

    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<EnemySpawnArea>();

        EntityQuery query = new EntityQueryBuilder(Allocator.Temp)
            .WithAll<EnemyTag, WanderMovement, EnemyWanderData, MoveSpeed, TargetEntity, LocalTransform>()
            .WithNone<Prefab>()
            .Build(ref state);

        state.RequireForUpdate(query);

        _random = new Random(98765);
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        float dt = SystemAPI.Time.DeltaTime;
        EnemySpawnArea area = SystemAPI.GetSingleton<EnemySpawnArea>();

        foreach (var (transform, speed, targetEntity, wanderData) in SystemAPI
                     .Query<RefRW<LocalTransform>, RefRO<MoveSpeed>, RefRO<TargetEntity>, RefRW<EnemyWanderData>>()
                     .WithAll<EnemyTag, WanderMovement>()
                     .WithNone<Prefab>())
        {
            if (targetEntity.ValueRO.Value != Entity.Null)
                continue;

            wanderData.ValueRW.ChangeDirectionTimer -= dt;

            if (wanderData.ValueRO.ChangeDirectionTimer <= 0f ||
                math.lengthsq(wanderData.ValueRO.Direction) < 0.001f)
            {
                float angle = _random.NextFloat(0f, math.PI * 2f);

                float localX = math.cos(angle);
                float localZ = math.sin(angle);

                wanderData.ValueRW.Direction = area.Right * localX +area.Forward * localZ;

                wanderData.ValueRW.Direction.y = 0f;
                wanderData.ValueRW.Direction = math.normalizesafe(wanderData.ValueRW.Direction);

                wanderData.ValueRW.ChangeDirectionTimer = _random.NextFloat(1f, 3f);
            }

            float3 position = transform.ValueRO.Position;
            position += wanderData.ValueRO.Direction * speed.ValueRO.moveSpeed * dt;

            float3 clampedPosition = ClampToRotatedArea(position, area, out bool hitBorder);

            if (hitBorder)
            {
                wanderData.ValueRW.Direction = -wanderData.ValueRO.Direction;
                wanderData.ValueRW.ChangeDirectionTimer = _random.NextFloat(0.5f, 1.5f);
            }

            transform.ValueRW.Position = clampedPosition;
        }
    }

    private static float3 ClampToRotatedArea(
        float3 worldPosition,
        EnemySpawnArea area,
        out bool hitBorder)
    {
        float3 fromCenter = worldPosition - area.Center;

        float localX = math.dot(fromCenter, area.Right);
        float localZ = math.dot(fromCenter, area.Forward);

        float halfX = area.Size.x * 0.5f;
        float halfZ = area.Size.y * 0.5f;

        float clampedX = math.clamp(localX, -halfX, halfX);
        float clampedZ = math.clamp(localZ, -halfZ, halfZ);

        hitBorder =
            localX != clampedX || localZ != clampedZ;

        float3 result = area.Center + area.Right * clampedX + area.Forward * clampedZ;

        result.y = worldPosition.y;

        return result;
    }
}