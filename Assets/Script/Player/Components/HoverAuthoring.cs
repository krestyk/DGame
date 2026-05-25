using Unity.Entities;
using UnityEngine;

public class HoverAuthoring : MonoBehaviour
{
    public Transform rayPoint;
    public float rayLength = 3f;
    public float targetHeight = 1.2f;
    public float springStrength = 80f;
    public float damping = 10f;
}

public class HoverBaker : Baker<HoverAuthoring>
{
    public override void Bake(HoverAuthoring authoring)
    {
        Entity mainEntity = GetEntity(TransformUsageFlags.Dynamic);

        Entity rayPointEntity = GetEntity(authoring.rayPoint, TransformUsageFlags.Dynamic);

        AddComponent(mainEntity, new Hover
        {
            RayPointEntity = rayPointEntity,
            RayLength = authoring.rayLength,
            TargetHeight = authoring.targetHeight,
            SpringStrength = authoring.springStrength,
            Damping = authoring.damping
        });
    }
}

public struct Hover :IComponentData
{
    public Entity RayPointEntity;
    public float RayLength;
    public float TargetHeight;
    public float SpringStrength;
    public float Damping;
}
