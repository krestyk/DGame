using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(ServerGameplayFixedGroup))]
[UpdateAfter(typeof(EnemyInstantChaseTargetSystem))]
[UpdateAfter(typeof(EnemyAggroDistanceTargetSystem))]
public partial struct EnemyChaseSystem : ISystem
{
    private ComponentLookup<LocalTransform> _transformLookup;

    public void OnCreate(ref SystemState state)
    {
        var query = new EntityQueryBuilder(Allocator.Temp)
            .WithAll<EnemyTag, TargetEntity, MoveSpeed, LocalTransform>()
            .WithNone<Prefab>()
            .Build(ref state);

        state.RequireForUpdate(query);

        _transformLookup = state.GetComponentLookup<LocalTransform>(true);
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        _transformLookup.Update(ref state);

        float dt = SystemAPI.Time.DeltaTime;

        foreach (var (enemyTransform, speed, targetEntity) in SystemAPI
                     .Query<RefRW<LocalTransform>, RefRO<MoveSpeed>, RefRO<TargetEntity>>()
                     .WithAll<EnemyTag, InstantChaseMovement>()
                     .WithNone<Prefab>())
        {
            MoveToTarget(
                ref enemyTransform.ValueRW,
                speed.ValueRO.moveSpeed,
                targetEntity.ValueRO.Value,
                dt
            );
        }

        foreach (var (enemyTransform, speed, targetEntity) in SystemAPI
                     .Query<RefRW<LocalTransform>, RefRO<MoveSpeed>, RefRO<TargetEntity>>()
                     .WithAll<EnemyTag, AggroOnDistanceMovement>()
                     .WithNone<Prefab>())
        {
            MoveToTarget(
                ref enemyTransform.ValueRW,
                speed.ValueRO.moveSpeed,
                targetEntity.ValueRO.Value,
                dt
            );
        }
    }

    private void MoveToTarget(
        ref LocalTransform enemyTransform,
        float moveSpeed,
        Entity target,
        float dt)
    {
        if (target == Entity.Null)
            return;

        if (!_transformLookup.HasComponent(target))
            return;

        float3 enemyPos = enemyTransform.Position;
        float3 targetPos = _transformLookup[target].Position;

        float3 dir = math.normalizesafe(targetPos - enemyPos);
        dir.y = 0f;

        enemyTransform.Position += dir * moveSpeed * dt;
    }
}