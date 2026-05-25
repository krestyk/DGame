using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;
using Unity.Mathematics;
using Unity.NetCode;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(ServerGameplayFixedGroup))]
public partial struct ProjectileFinalizeSystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<BeginSimulationEntityCommandBufferSystem.Singleton>();
        state.RequireForUpdate<GamePrefabRegistry>();

        EntityQuery query = new EntityQueryBuilder(Allocator.Temp)
            .WithAll<ProjectileBuild>()
            .WithAll<BuildSource>()
            .WithAll<BuildSpawnPosition>()
            .WithAll<BuildDirection>()
            .WithAll<BuildAim2D>()
            .WithAll<BuildDamage>()
            .WithAll<BuildSpeed>()
            .WithAll<BuildLifetime>()
            .WithAll<BuildCrit>()
            .Build(ref state);

        state.RequireForUpdate(query);
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        EntityCommandBuffer ecb = SystemAPI
            .GetSingleton<BeginSimulationEntityCommandBufferSystem.Singleton>()
            .CreateCommandBuffer(state.WorldUnmanaged);

        GamePrefabRegistry prefabs = SystemAPI.GetSingleton<GamePrefabRegistry>();

        foreach (var (projectileBuild, source, buildEntity) in SystemAPI
                     .Query<RefRO<ProjectileBuild>, RefRO<BuildSource>>()
                     .WithAll<BuildSpawnPosition>()
                     .WithAll<BuildDirection>()
                     .WithAll<BuildAim2D>()
                     .WithAll<BuildDamage>()
                     .WithAll<BuildSpeed>()
                     .WithAll<BuildLifetime>()
                     .WithEntityAccess())
        {
            BuildSpawnPosition spawnPosition =
                SystemAPI.GetComponent<BuildSpawnPosition>(buildEntity);

            BuildDirection direction =
                SystemAPI.GetComponent<BuildDirection>(buildEntity);

            BuildAim2D aim2D =
                SystemAPI.GetComponent<BuildAim2D>(buildEntity);

            BuildDamage damage =
                SystemAPI.GetComponent<BuildDamage>(buildEntity);

            BuildSpeed speed =
                SystemAPI.GetComponent<BuildSpeed>(buildEntity);

            BuildLifetime lifetime =
                SystemAPI.GetComponent<BuildLifetime>(buildEntity);

            BuildCrit crit = SystemAPI.GetComponent<BuildCrit>(buildEntity);

            // Finalniy shag: sozdaem realnuyu server pulyu iz build entity
            Entity projectile = ecb.Instantiate(prefabs.ServerProjectilePrefab);

            ecb.SetComponent(
                projectile,
                LocalTransform.FromPosition(spawnPosition.Value)
            );

            ecb.AddComponent<ServerProjectileTag>(projectile);

            ecb.AddComponent(projectile, new ProjectileOwner
            {
                Value = source.ValueRO.Value
            });

            ecb.AddComponent(projectile, new ProjectileDamage
            {
                Value = damage.Value
            });

            ecb.AddComponent(projectile, new ProjectileVelocity
            {
                Value = direction.Value * speed.Value
            });

            ecb.AddComponent(projectile, new ProjectileLifetime
            {
                Value = lifetime.Value
            });

            ecb.AddComponent(projectile, new ProjectileVisualId
            {
                Value = projectileBuild.ValueRO.VisualId
            });
            ecb.AddComponent(projectile, new ProjectileCrit
            {
                Chance = crit.Chance,
                Multiplier = crit.Multiplier
            });

            ecb.AddComponent<DestroyOnHit>(projectile);

            foreach (var (_, connectionEntity) in SystemAPI
                         .Query<RefRO<NetworkStreamInGame>>()
                         .WithEntityAccess())
            {
                // Klientam otpravlyaem RPC dlya vizualnoy puli
                Entity vfxRpc = ecb.CreateEntity();

                ecb.AddComponent(vfxRpc, new AttackVfxRpc
                {
                    AttackId = projectileBuild.ValueRO.AttackId,
                    VisualId = projectileBuild.ValueRO.VisualId,
                    Position = spawnPosition.Value,
                    Aim = aim2D.Value,

                    Speed = speed.Value,
                    Lifetime = lifetime.Value
                });

                ecb.AddComponent(vfxRpc, new SendRpcCommandRequest
                {
                    TargetConnection = connectionEntity
                });
            }

            ecb.DestroyEntity(buildEntity);
        }
    }
}