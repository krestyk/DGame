using Unity.Entities;
using Unity.Mathematics;
using Unity.Rendering;
using UnityEngine;

public class HitFlashOverlayAuthoring : MonoBehaviour
{
    private class Baker : Baker<HitFlashOverlayAuthoring>
    {
        public override void Bake(HitFlashOverlayAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);

            AddComponent(entity, new URPMaterialPropertyBaseColor
            {
                Value = new float4(1f, 1f, 1f, 0f)
            });
        }
    }
}