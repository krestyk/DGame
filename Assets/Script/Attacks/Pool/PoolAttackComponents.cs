using Unity.Entities;
using Unity.Mathematics;

public struct PoolAttackRequest : IComponentData
{
    public Entity Source;
    public int AttackId;

    public float2 Aim;
    public float3 TargetPosition;
}

public struct FallingPoolAttack : IComponentData
{
    public Entity Source;

    public int AttackId;
    public int AreaId;

    public float3 StartPosition;
    public float3 TargetPosition;

    public float FallTimer;
    public float FallDuration;
}

public struct CreatePeriodicAreaBuildRequest : IComponentData
{
    public Entity Source;
    public int AreaId;
    public float3 Position;
}

public struct PeriodicDamageArea : IComponentData
{
    public Entity Source;

    public float DamagePerTick;
    public float Radius;

    public float TickTimer;
    public float TickInterval;

    public float Lifetime;
}