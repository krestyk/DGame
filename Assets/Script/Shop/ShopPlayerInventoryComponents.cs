using Unity.Entities;

public struct OwnedShopItemElement : IBufferElementData
{
    public int ItemId;
    public int Stacks;
}

public struct DamageBonus : IComponentData
{
    public float Flat;
    public float Percent;
}

public struct ProjectileSpeedBonus : IComponentData
{
    public float Flat;
    public float Percent;
}

public struct LifetimeBonus : IComponentData
{
    public float Flat;
    public float Percent;
}

public struct RadiusBonus : IComponentData
{
    public float Flat;
    public float Percent;
}

public struct HomingProjectilesBonus : IComponentData
{
    public float TurnSpeed;
    public float SearchRadius;
}

public struct SpawnPuddleOnHitBonus : IComponentData
{
    public float Chance;

    public float DamagePerTick;
    public float Radius;
    public float TickInterval;
    public float Lifetime;
}

public struct CritBonus : IComponentData
{
    public float Chance;
    public float Multiplier;
}

public struct BuildCrit : IComponentData
{
    public float Chance;
    public float Multiplier;
}