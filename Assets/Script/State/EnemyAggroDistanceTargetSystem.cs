using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;
using Unity.Transforms;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(ServerGameplayFixedGroup))]
public partial struct EnemyAggroDistanceTargetSystem : ISystem
{
    private ComponentLookup<LocalTransform> _transformLookup;

    public void OnCreate(ref SystemState state)
    {
        var query = new EntityQueryBuilder(Allocator.Temp)
            .WithAll<EnemyTag, TargetEntity, EnemyAggroRadius, LocalTransform>()
            .WithNone<Prefab>()
            .Build(ref state);

        state.RequireForUpdate(query);

        _transformLookup = state.GetComponentLookup<LocalTransform>(true);
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        _transformLookup.Update(ref state);

        foreach (var (enemyTransform, aggroRadius, targetEntity) in SystemAPI
                     .Query<RefRO<LocalTransform>, RefRO<EnemyAggroRadius>, RefRW<TargetEntity>>()
                     .WithAll<EnemyTag, AggroOnDistanceMovement>()
                     .WithNone<Prefab>())
        {
            Entity currentTarget = targetEntity.ValueRO.Value;

            if (currentTarget != Entity.Null && _transformLookup.HasComponent(currentTarget))
                continue;

            targetEntity.ValueRW.Value = Entity.Null;

            Entity closestPlayer = Entity.Null;
            float closestDistSq = float.MaxValue;

            float3 enemyPos = enemyTransform.ValueRO.Position;
            float aggroRadiusSq = aggroRadius.ValueRO.Value * aggroRadius.ValueRO.Value;

            foreach (var (playerTransform, playerEntity) in SystemAPI
                         .Query<RefRO<LocalTransform>>()
                         .WithAll<GhostOwner>()
                         .WithNone<Prefab>()
                         .WithEntityAccess())
            {
                float distSq = math.distancesq(enemyPos, playerTransform.ValueRO.Position);

                if (distSq > aggroRadiusSq)
                    continue;

                if (distSq < closestDistSq)
                {
                    closestDistSq = distSq;
                    closestPlayer = playerEntity;
                }
            }

            targetEntity.ValueRW.Value = closestPlayer;
        }
    }
}