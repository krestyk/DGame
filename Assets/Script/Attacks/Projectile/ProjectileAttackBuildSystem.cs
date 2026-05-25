using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;
using Unity.Mathematics;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(ServerGameplayFixedGroup))]
public partial struct ProjectileAttackBuildSystem : ISystem
{
    private int _nextVisualId;

    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<BeginSimulationEntityCommandBufferSystem.Singleton>();
        state.RequireForUpdate<ProjectileAttackElement>();

        EntityQuery query = new EntityQueryBuilder(Allocator.Temp)
            .WithAll<ProjectileAttackRequest>()
            .Build(ref state);

        state.RequireForUpdate(query);
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        EntityCommandBuffer ecb = SystemAPI
            .GetSingleton<BeginSimulationEntityCommandBufferSystem.Singleton>()
            .CreateCommandBuffer(state.WorldUnmanaged);

        DynamicBuffer<ProjectileAttackElement> projectileAttacks =
            SystemAPI.GetSingletonBuffer<ProjectileAttackElement>(true);

        foreach (var (request, requestEntity) in SystemAPI
                     .Query<RefRO<ProjectileAttackRequest>>()
                     .WithEntityAccess())
        {
            Entity source = request.ValueRO.Source;
            int attackId = request.ValueRO.AttackId;

            if (!SystemAPI.HasComponent<LocalTransform>(source))
            {
                ecb.DestroyEntity(requestEntity);
                continue;
            }

            if (!TryFindProjectileAttack(projectileAttacks, attackId, out ProjectileAttackElement attackData))
            {
                ecb.DestroyEntity(requestEntity);
                continue;
            }

            float2 aim2 = math.normalizesafe(request.ValueRO.Aim);

            if (math.lengthsq(aim2) < 0.001f)
            {
                ecb.DestroyEntity(requestEntity);
                continue;
            }

            LocalTransform sourceTransform = SystemAPI.GetComponent<LocalTransform>(source);

            float3 direction = new float3(aim2.x, 0f, aim2.y);
            float3 spawnPosition = sourceTransform.Position + direction * 0.8f;

            _nextVisualId++;
            int visualId = _nextVisualId;


            // Sozdaem vremennuyu build entity dlya puli
            Entity buildEntity = ecb.CreateEntity();


            // Zapolnyaem bazovie dannie puli iz attack definition
            ecb.AddComponent(buildEntity, new ProjectileBuild
            {
                AttackId = attackId,
                VisualId = visualId
            });

            ecb.AddComponent(buildEntity, new BuildSource
            {
                Value = source
            });

            ecb.AddComponent(buildEntity, new BuildSpawnPosition
            {
                Value = spawnPosition
            });

            ecb.AddComponent(buildEntity, new BuildDirection
            {
                Value = direction
            });

            ecb.AddComponent(buildEntity, new BuildAim2D
            {
                Value = aim2
            });

            ecb.AddComponent(buildEntity, new BuildDamage
            {
                Value = attackData.Damage
            });

            ecb.AddComponent(buildEntity, new BuildSpeed
            {
                Value = attackData.ProjectileSpeed
            });

            ecb.AddComponent(buildEntity, new BuildLifetime
            {
                Value = attackData.ProjectileLifetime
            });

            ecb.AddComponent(buildEntity, new BuildCrit
            {
                Chance = 0f,
                Multiplier = 1.5f
            });

            ecb.DestroyEntity(requestEntity);
        }
    }

    private static bool TryFindProjectileAttack(
        DynamicBuffer<ProjectileAttackElement> attacks,
        int attackId,
        out ProjectileAttackElement result)
    {
        for (int i = 0; i < attacks.Length; i++)
        {
            ProjectileAttackElement attack = attacks[i];

            if (attack.AttackId != attackId)
                continue;

            result = attack;
            return true;
        }

        result = default;
        return false;
    }
}