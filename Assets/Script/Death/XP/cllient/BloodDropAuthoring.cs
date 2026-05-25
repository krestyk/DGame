using Unity.Entities;
using UnityEngine;

public class BloodDropAuthoring : MonoBehaviour
{
    private class Baker : Baker<BloodDropAuthoring>
    {
        public override void Bake(BloodDropAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent<BloodDropTag>(entity);
        }
    }
}