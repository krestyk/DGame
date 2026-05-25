using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(ServerGameplayFixedGroup))]
public partial struct TimeBasedEnemySpawnSystem : ISystem
{
    private Random _random;

    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<BeginSimulationEntityCommandBufferSystem.Singleton>();
        state.RequireForUpdate<MatchSpawnTimer>();
        state.RequireForUpdate<EnemySpawnSessionConfig>();
        state.RequireForUpdate<EnemySpawnArea>();
        state.RequireForUpdate<GamePrefabRegistry>();

        _random = new Random(123456);
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        float dt = SystemAPI.Time.DeltaTime;

        RefRW<MatchSpawnTimer> matchTimer = SystemAPI.GetSingletonRW<MatchSpawnTimer>();
        matchTimer.ValueRW.Time += dt;

        float matchTime = matchTimer.ValueRO.Time;

        EnemySpawnArea spawnArea = SystemAPI.GetSingleton<EnemySpawnArea>();
        GamePrefabRegistry prefabRegistry = SystemAPI.GetSingleton<GamePrefabRegistry>();

        EntityCommandBuffer ecb = SystemAPI
            .GetSingleton<BeginSimulationEntityCommandBufferSystem.Singleton>()
            .CreateCommandBuffer(state.WorldUnmanaged);

        DynamicBuffer<EnemySpawnSessionElement> sessions =
            SystemAPI.GetSingletonBuffer<EnemySpawnSessionElement>();

        for (int i = 0; i < sessions.Length; i++)
        {
            EnemySpawnSessionElement session = sessions[i];

            if (matchTime < session.StartTime)
                continue;

            if (matchTime > session.EndTime)
                continue;

            int aliveFromSession = CountAliveAndPendingFromSession(ref state, session.SessionId);

            if (aliveFromSession >= session.MaxAlive)
                continue;

            session.Timer -= dt;

            if (session.Timer > 0f)
            {
                sessions[i] = session;
                continue;
            }

            session.Timer = session.SpawnInterval;

            int canSpawn = session.MaxAlive - aliveFromSession;
            int spawnCount = math.min(session.SpawnCount, canSpawn);

            for (int spawnIndex = 0; spawnIndex < spawnCount; spawnIndex++)
            {
                CreatePendingSpawn(
                    ref ecb,
                    session,
                    spawnArea,
                    prefabRegistry,
                    ref _random
                );
            }

            sessions[i] = session;
        }
    }

    private int CountAliveAndPendingFromSession(ref SystemState state, int sessionId)
    {
        int count = 0;

        foreach (RefRO<EnemySpawnedFromSession> spawnedFromSession in SystemAPI
                     .Query<RefRO<EnemySpawnedFromSession>>()
                     .WithAll<EnemyTag>()
                     .WithNone<Prefab>())
        {
            if (spawnedFromSession.ValueRO.SessionId == sessionId)
                count++;
        }

        foreach (RefRO<PendingEnemySpawn> pending in SystemAPI
                     .Query<RefRO<PendingEnemySpawn>>())
        {
            if (pending.ValueRO.SessionId == sessionId)
                count++;
        }

        return count;
    }

    private static void CreatePendingSpawn(
    ref EntityCommandBuffer ecb,
    EnemySpawnSessionElement session,
    EnemySpawnArea area,
    GamePrefabRegistry prefabRegistry,
    ref Random random)
    {
        if (session.EnemyPrefab == Entity.Null)
            return;

        if (prefabRegistry.EnemySpawnTelegraphPrefab == Entity.Null)
            return;

        float3 spawnPosition = GetRandomSpawnPosition(area, ref random);

        Entity telegraph = ecb.Instantiate(prefabRegistry.EnemySpawnTelegraphPrefab);

        ecb.SetComponent(telegraph, LocalTransform.FromPosition(spawnPosition));

        ecb.SetComponent(telegraph, new EnemySpawnTelegraph
        {
            Duration = prefabRegistry.EnemySpawnTelegraphDelay
        });

        ecb.AddComponent(telegraph, new PendingEnemySpawn
        {
            EnemyPrefab = session.EnemyPrefab,
            Position = spawnPosition,
            Delay = prefabRegistry.EnemySpawnTelegraphDelay,
            SessionId = session.SessionId,
            HealthMultiplier = session.HealthMultiplier
        });
    }

    private static float3 GetRandomSpawnPosition(
     EnemySpawnArea area,
     ref Random random)
    {
        float localX = random.NextFloat(-area.Size.x * 0.5f, area.Size.x * 0.5f);
        float localZ = random.NextFloat(-area.Size.y * 0.5f, area.Size.y * 0.5f);

        float objectY = 1f;

        float3 position =
            area.Center +
            area.Right * localX +
            area.Forward * localZ;

        position.y = objectY;

        return position;
    }
}