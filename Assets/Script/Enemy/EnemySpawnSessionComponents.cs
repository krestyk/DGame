using Unity.Entities;

public struct MatchSpawnTimer : IComponentData
{
    public float Time;
}

public struct EnemySpawnSessionConfig : IComponentData
{
}

public struct EnemySpawnSessionElement : IBufferElementData
{
    public int SessionId;

    public Entity EnemyPrefab;

    public float StartTime;
    public float EndTime;

    public float SpawnInterval;
    public float Timer;

    public int SpawnCount;
    public int MaxAlive;

    public float HealthMultiplier;
}

public struct EnemySpawnedFromSession : IComponentData
{
    public int SessionId;
}