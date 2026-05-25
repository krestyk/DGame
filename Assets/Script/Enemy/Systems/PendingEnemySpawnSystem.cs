using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(ServerGameplayFixedGroup))]
public partial struct PendingEnemySpawnSystem : ISystem
{
    private ComponentLookup<AllowedEnemyMovement> _allowedMovementLookup;
    private ComponentLookup<Health> _healthLookup;
    private ComponentLookup<LocalTransform> _localTransformLookup;

    private Random _random;

    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<BeginSimulationEntityCommandBufferSystem.Singleton>();

        EntityQuery query = new EntityQueryBuilder(Allocator.Temp)
            .WithAll<PendingEnemySpawn>()
            .Build(ref state);

        state.RequireForUpdate(query);

        _allowedMovementLookup = state.GetComponentLookup<AllowedEnemyMovement>(true);
        _healthLookup = state.GetComponentLookup<Health>(true);
        _localTransformLookup = state.GetComponentLookup<LocalTransform>(true);

        _random = new Random(987654);
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        float dt = SystemAPI.Time.DeltaTime;

        _allowedMovementLookup.Update(ref state);
        _healthLookup.Update(ref state);
        _localTransformLookup.Update(ref state);

        EntityCommandBuffer ecb = SystemAPI
            .GetSingleton<BeginSimulationEntityCommandBufferSystem.Singleton>()
            .CreateCommandBuffer(state.WorldUnmanaged);

        foreach ((RefRW<PendingEnemySpawn> pending, Entity telegraphEntity) in SystemAPI
                     .Query<RefRW<PendingEnemySpawn>>()
                     .WithEntityAccess())
        {
            pending.ValueRW.Delay -= dt;

            if (pending.ValueRO.Delay > 0f)
                continue;

            SpawnEnemy(
                ref ecb,
                pending.ValueRO,
                _allowedMovementLookup,
                _healthLookup,
                _localTransformLookup,
                ref _random
            );

            ecb.DestroyEntity(telegraphEntity);
        }
    }

    private static void SpawnEnemy(
        ref EntityCommandBuffer ecb,
        PendingEnemySpawn pending,
        ComponentLookup<AllowedEnemyMovement> allowedMovementLookup,
        ComponentLookup<Health> healthLookup,
        ComponentLookup<LocalTransform> localTransformLookup,
        ref Random random)
    {
        if (pending.EnemyPrefab == Entity.Null)
            return;

        Entity enemy = ecb.Instantiate(pending.EnemyPrefab);

        LocalTransform spawnTransform;

        if (localTransformLookup.HasComponent(pending.EnemyPrefab))
        {
            // ÑAÑuÑÇÑvÑ} transform ÑÉ prefab: scale Ñy rotation ÑÉÑÄÑáÑÇÑpÑ~ÑëÑêÑÑÑÉÑë.
            spawnTransform = localTransformLookup[pending.EnemyPrefab];

            // ÑMÑuÑ~ÑëÑuÑ} ÑÑÑÄÑ|ÑéÑ{ÑÄ ÑÅÑÄÑxÑyÑàÑyÑê.
            spawnTransform.Position = pending.Position;
        }
        else
        {
            // ÑHÑpÑÅÑpÑÉÑ~ÑÄÑz ÑrÑpÑÇÑyÑpÑ~ÑÑ, ÑuÑÉÑ|Ñy Ñ~Ñp prefab ÑÅÑÄÑâÑuÑ}ÑÖ-ÑÑÑÄ Ñ~ÑuÑÑ LocalTransform.
            spawnTransform = LocalTransform.FromPosition(pending.Position);
        }

        ecb.SetComponent(enemy, spawnTransform);

        ecb.AddComponent(enemy, new EnemySpawnedFromSession
        {
            SessionId = pending.SessionId
        });

        ApplyHealthScaling(
            ref ecb,
            enemy,
            pending,
            healthLookup
        );

        if (allowedMovementLookup.HasComponent(pending.EnemyPrefab))
        {
            AllowedEnemyMovement allowedMovement = allowedMovementLookup[pending.EnemyPrefab];

            ApplyRandomAllowedMovement(
                ref ecb,
                enemy,
                allowedMovement,
                ref random
            );
        }
    }

    private static void ApplyHealthScaling(
        ref EntityCommandBuffer ecb,
        Entity enemy,
        PendingEnemySpawn pending,
        ComponentLookup<Health> healthLookup)
    {
        if (!healthLookup.HasComponent(pending.EnemyPrefab))
            return;

        Health baseHealth = healthLookup[pending.EnemyPrefab];

        float maxHealth = baseHealth.MaxValue * pending.HealthMultiplier;

        ecb.SetComponent(enemy, new Health
        {
            Value = maxHealth,
            MaxValue = maxHealth
        });
    }

    private static void ApplyRandomAllowedMovement(
        ref EntityCommandBuffer ecb,
        Entity enemy,
        AllowedEnemyMovement allowed,
        ref Random random)
    {
        ecb.SetComponentEnabled<InstantChaseMovement>(enemy, false);
        ecb.SetComponentEnabled<AggroOnDistanceMovement>(enemy, false);
        ecb.SetComponentEnabled<WanderMovement>(enemy, false);
        ecb.SetComponentEnabled<StationaryMovement>(enemy, false);

        int allowedCount = 0;

        if (allowed.AllowInstantChase)
            allowedCount++;

        if (allowed.AllowAggroOnDistance)
            allowedCount++;

        if (allowed.AllowWander)
            allowedCount++;

        if (allowed.AllowStationary)
            allowedCount++;

        if (allowedCount == 0)
        {
            ecb.SetComponentEnabled<InstantChaseMovement>(enemy, true);
            return;
        }

        int selected = random.NextInt(0, allowedCount);
        int index = 0;

        if (allowed.AllowInstantChase)
        {
            if (index == selected)
            {
                ecb.SetComponentEnabled<InstantChaseMovement>(enemy, true);
                return;
            }

            index++;
        }

        if (allowed.AllowAggroOnDistance)
        {
            if (index == selected)
            {
                ecb.SetComponentEnabled<AggroOnDistanceMovement>(enemy, true);
                ecb.SetComponentEnabled<WanderMovement>(enemy, true);
                return;
            }

            index++;
        }

        if (allowed.AllowWander)
        {
            if (index == selected)
            {
                ecb.SetComponentEnabled<WanderMovement>(enemy, true);
                return;
            }

            index++;
        }

        if (allowed.AllowStationary)
        {
            if (index == selected)
            {
                ecb.SetComponentEnabled<StationaryMovement>(enemy, true);
            }
        }
    }
}