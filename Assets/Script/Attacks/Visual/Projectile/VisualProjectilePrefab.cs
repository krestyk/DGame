using Unity.Entities;
using Unity.Mathematics;

public struct VisualProjectilePrefab : IComponentData
{
    public Entity Value;
}

public struct VisualProjectileTag : IComponentData { }

public struct VisualProjectileVelocity : IComponentData
{
    public float3 Value;
}

public struct VisualProjectileLifetime : IComponentData
{
    public float Value;
}