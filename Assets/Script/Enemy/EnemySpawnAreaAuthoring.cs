using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

public struct EnemySpawnArea : IComponentData
{
    public float3 Center;
    public float2 Size;

    public float3 Right;
    public float3 Forward;
}

public class EnemySpawnAreaAuthoring : MonoBehaviour
{
}

public class EnemySpawnAreaBaker : Baker<EnemySpawnAreaAuthoring>
{
    public override void Bake(EnemySpawnAreaAuthoring authoring)
    {
        Entity entity = GetEntity(TransformUsageFlags.None);

        Transform t = authoring.transform;

        AddComponent(entity, new EnemySpawnArea
        {
            Center = t.position,
            Size = new float2(t.localScale.x, t.localScale.z),

            Right = t.right,
            Forward = t.forward
        });
    }
}