using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

public class HitboxAuthoring : MonoBehaviour
{
    public Transform HitboxTransform;
}

public class HitboxBaker : Baker<HitboxAuthoring>
{
    public override void Bake(HitboxAuthoring authoring)
    {
        Entity entity = GetEntity(TransformUsageFlags.Dynamic);

        if (authoring.HitboxTransform == null)
            return;

        Vector3 localPosition = authoring.HitboxTransform.localPosition;
        Vector3 localScale = authoring.HitboxTransform.localScale;

        AddComponent(entity, new HitBox
        {

            Size = new float2(
                math.abs(localScale.x),
                math.abs(localScale.z)
            ),


            Offset = new float3(
                localPosition.x,
                0f,
                localPosition.z
            )
        });
    }
}