using Unity.Entities;
using UnityEngine;

public class EnemySpawnTelegraphAuthoring : MonoBehaviour
{
    private class Baker : Baker<EnemySpawnTelegraphAuthoring>
    {
        public override void Bake(EnemySpawnTelegraphAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);

            AddComponent(entity, new EnemySpawnTelegraph
            {
                Duration = 0.5f
            });
        }
    }
}