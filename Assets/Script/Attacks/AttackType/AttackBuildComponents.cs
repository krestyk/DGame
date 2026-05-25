using Unity.Entities;
using Unity.Mathematics;

public struct ProjectileBuild : IComponentData
{
    public int AttackId;
    public int VisualId;
}

public struct BuildSource : IComponentData
{
    public Entity Value;
}

public struct BuildSpawnPosition : IComponentData
{
    public float3 Value;
}

public struct BuildDirection : IComponentData
{
    public float3 Value;
}

public struct BuildAim2D : IComponentData
{
    public float2 Value;
}

public struct BuildDamage : IComponentData
{
    public float Value;
}

public struct BuildSpeed : IComponentData
{
    public float Value;
}

public struct BuildLifetime : IComponentData
{
    public float Value;
}