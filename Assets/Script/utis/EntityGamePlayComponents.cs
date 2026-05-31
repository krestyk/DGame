using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;

public struct Team : IComponentData
{
    public int Value;
}


public struct Health : IComponentData
{
    [GhostField] public float Value;
    [GhostField] public float MaxValue;
}

public struct HitBox : IComponentData
{
    public float2 Size;
    public float3 Offset;
}

public struct HurtBox : IComponentData
{
    public float2 Size;
    public float3 Offset;
}

public struct DamageEvent : IComponentData
{
    public Entity Source;
    public Entity Target;
    public float Damage;

    public bool IsCritical;
}

public struct EnemyTag : IComponentData
{
}

public struct EnemyMoveMode : IComponentData
{
    public EnemyMoveModeType Value;
}

public enum EnemyMoveModeType : byte
{
    FollowOnSpawn = 0,
    RandomWalk = 1,
    AggroOnDistance = 2,
    Stationary = 3,
}