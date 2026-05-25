using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;

[GhostComponent]
public struct EnemySpawnTelegraph : IComponentData
{
    public float Duration;
}

public struct PendingEnemySpawn : IComponentData
{
    public Entity EnemyPrefab;
    public float3 Position;
    public float Delay;

    public int SessionId;
    public float HealthMultiplier;
}