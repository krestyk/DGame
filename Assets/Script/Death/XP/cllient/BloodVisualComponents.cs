using Unity.Entities;
using Unity.Mathematics;

public struct BloodDropTag : IComponentData
{
}

public struct BloodSurfaceTag : IComponentData
{
}

public struct BloodPaintedTag : IComponentData
{
}

public struct BloodPaintSurface : IComponentData
{
    public float2 WorldMinXZ;
    public float2 WorldMaxXZ;

    public int TextureSize;
    public int BrushRadius;
}

public struct BloodPaintEvent : IComponentData
{
    public Entity SurfaceEntity;
    public Entity BloodEntity;
    public float3 WorldPosition;
}