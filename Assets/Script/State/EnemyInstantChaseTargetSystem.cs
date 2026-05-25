using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;
using Unity.Transforms;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(ServerGameplayFixedGroup))]
public partial struct EnemyInstantChaseTargetSystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        var query = new EntityQueryBuilder(Allocator.Temp)
            .WithAll<EnemyTag, TargetEntity, LocalTransform>()
            .WithNone<Prefab>()
            .Build(ref state);

        state.RequireForUpdate(query);
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        foreach (var (enemyTransform, targetEntity) in SystemAPI
                     .Query<RefRO<LocalTransform>, RefRW<TargetEntity>>()
                     .WithAll<EnemyTag, InstantChaseMovement>()
                     .WithNone<Prefab>())
        {
            Entity closestPlayer = Entity.Null;
            float closestDistSq = float.MaxValue;

            float3 enemyPos = enemyTransform.ValueRO.Position;

            foreach (var (playerTransform, playerEntity) in SystemAPI
                         .Query<RefRO<LocalTransform>>()
                         .WithAll<GhostOwner>()
                         .WithNone<Prefab>()
                         .WithEntityAccess())
            {
                float distSq = math.distancesq(enemyPos, playerTransform.ValueRO.Position);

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