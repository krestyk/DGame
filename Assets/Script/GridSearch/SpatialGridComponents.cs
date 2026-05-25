using Unity.Entities;
using Unity.Mathematics;

public enum SpatialLayer : byte
{
    None = 0,
    Player = 1,
    Enemy = 2,
    Pickup = 3,
    Projectile = 4,
    Summon = 5
}

public struct SpatialTarget : IComponentData
{
    public SpatialLayer Layer;
}

public struct SpatialGridConfig : IComponentData
{
    public float CellSize;
    public float3 Center;
    public float2 Size;
}

public struct SpatialGridEntry
{
    public Entity Entity;
    public float3 Position;
    public SpatialLayer Layer;
    public int Team;
}

// Odin objekt v gride
public struct SpatialGridEntryElement : IBufferElementData
{
    public int CellHash;
    public SpatialGridEntry Entry;
}

// Gde nachinaetsya kletka v entries buffer
public struct SpatialGridCellRangeElement : IBufferElementData
{
    public int CellHash;
    public int Start;
    public int Count;
}