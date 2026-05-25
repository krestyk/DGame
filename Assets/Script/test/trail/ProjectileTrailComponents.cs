using Unity.Entities;
using Unity.Mathematics;

public struct ProjectileTrailEmitter : IComponentData
{
    public float PointMinDistance;
    public float PointLifetime;

    public float RadiusNearProjectile;
    public float RadiusAtTail;

    public int MaxPoints;
    public int RingSegments;

    public float3 LastPosition;
    public bool HasLastPosition;
}