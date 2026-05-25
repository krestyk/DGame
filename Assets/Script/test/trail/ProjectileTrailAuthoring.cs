using Unity.Entities;
using UnityEngine;

public class ProjectileTrailAuthoring : MonoBehaviour
{
    [Header("Points")]
    public float PointMinDistance = 0.08f;
    public float PointLifetime = 0.25f;

    [Header("Shpe")]
    public float RadiusNearProjectile = 0.12f;
    public float RadiusAtTail = 0.01f;

    [Header("Qualty")]
    public int MaxPoints = 22;
    public int RingSegments = 8;

    private class Baker : Baker<ProjectileTrailAuthoring>
    {
        public override void Bake(ProjectileTrailAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);

            AddComponent(entity, new ProjectileTrailEmitter
            {
                PointMinDistance = authoring.PointMinDistance,
                PointLifetime = authoring.PointLifetime,
                RadiusNearProjectile = authoring.RadiusNearProjectile,
                RadiusAtTail = authoring.RadiusAtTail,
                MaxPoints = authoring.MaxPoints,
                RingSegments = authoring.RingSegments,
                LastPosition = default,
                HasLastPosition = false
            });
        }
    }
}