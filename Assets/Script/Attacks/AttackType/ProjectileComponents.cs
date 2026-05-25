using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;

public struct ServerProjectileTag : IComponentData { }

public struct ProjectileOwner : IComponentData
{
    public Entity Value;
}

public struct ProjectileDamage : IComponentData
{
    public float Value;
}

public struct ProjectileVelocity : IComponentData
{
    public float3 Value;
}

public struct ProjectileLifetime : IComponentData
{
    public float Value;
}

public struct ProjectileAttackRequest : IComponentData
{
    public Entity Source;
    public int AttackId;
    public float2 Aim;
}
public struct AttackVfxRpc : IRpcCommand
{
    public int AttackId;
    public float3 Position;
    public float2 Aim;
    public int VisualId;

    public float Speed;
    public float Lifetime;
}

public struct ProjectileHitEvent : IComponentData
{
    public Entity Projectile;
    public Entity Target;
    public Entity Source;
    public float3 HitPosition;
}

public struct DestroyOnHit : IComponentData
{
}

public struct ProjectileVisualId : IComponentData
{
    public int Value;
}

public struct DestroyProjectileVfxRpc : IRpcCommand
{
    public int VisualId;
}

public struct ProjectileCrit : IComponentData
{
    public float Chance;
    public float Multiplier;
}