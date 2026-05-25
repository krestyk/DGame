using Unity.Entities;
using Unity.Mathematics;

public struct AttackRequest : IComponentData
{
    public Entity source;
    public int attackId;

    public float2 Aim;
    public float3 TargetPosition;
}

public enum AttackType : byte
{
    Projectile = 0,
    Hitscan = 1,
    Melee = 2,
    Area = 3,
    Pool = 4,
    Aura = 5
}