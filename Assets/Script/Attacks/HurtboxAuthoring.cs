using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

public class HurtboxAuthoring : MonoBehaviour
{
    public Transform HurtboxTransform;
}

public class HurtboxBaker : Baker<HurtboxAuthoring>
{
    public override void Bake(HurtboxAuthoring authoring)
    {
        Entity entity = GetEntity(TransformUsageFlags.Dynamic);

        if (authoring.HurtboxTransform == null)
            return;

        Vector3 localPosition = authoring.HurtboxTransform.localPosition;
        Vector3 localScale = authoring.HurtboxTransform.localScale;

        AddComponent(entity, new HurtBox
        {
            Size = new float2(localScale.x, localScale.z),
            Offset = new float3(localPosition.x, 0f, localPosition.z)
        });
    }
}