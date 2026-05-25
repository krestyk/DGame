using Unity.Entities;
using Unity.Mathematics;

public struct InstantChaseMovement : IComponentData, IEnableableComponent
{
}

public struct AggroOnDistanceMovement : IComponentData, IEnableableComponent
{
}

public struct WanderMovement : IComponentData, IEnableableComponent
{
}

public struct StationaryMovement : IComponentData, IEnableableComponent
{
}

public struct EnemyAggroRadius : IComponentData
{
    public float Value;
}

public struct TargetEntity : IComponentData
{
    public Entity Value;
}

public struct AllowedEnemyMovement : IComponentData
{
    public bool AllowInstantChase;
    public bool AllowAggroOnDistance;
    public bool AllowWander;
    public bool AllowStationary;
}

public struct EnemyWanderData : IComponentData
{
    public float3 Direction;
    public float ChangeDirectionTimer;
}