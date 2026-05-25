using Unity.Entities;
using UnityEngine;

public class MoneyVisualAuthoring : MonoBehaviour
{
    private class Baker : Baker<MoneyVisualAuthoring>
    {
        public override void Bake(MoneyVisualAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);

            AddComponent(entity, new MoneyVisual
            {
                MoneyId = -1,
                Amount = 0
            });
        }
    }
}