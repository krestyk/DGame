using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

public class SpatialGridConfigAuthoring : MonoBehaviour
{
    public float CellSize = 4f;
    public Vector2 Size = new Vector2(40f, 40f);
    public bool DrawDebug = true;

    private class Baker : Baker<SpatialGridConfigAuthoring>
    {
        public override void Bake(SpatialGridConfigAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.None);

            AddComponent(entity, new SpatialGridConfig
            {
                CellSize = authoring.CellSize,
                Center = authoring.transform.position,
                Size = new float2(authoring.Size.x, authoring.Size.y)
            });

            // Tut budet hranitsya sam grid
            AddBuffer<SpatialGridEntryElement>(entity);

            // Tut budut hranitsya granitsy kletok
            AddBuffer<SpatialGridCellRangeElement>(entity);
        }
    }

    private void OnDrawGizmos()
    {
        if (!DrawDebug)
            return;

        if (CellSize <= 0f)
            return;

        Gizmos.color = Color.red;

        Vector3 center = transform.position;

        float halfX = Size.x * 0.5f;
        float halfZ = Size.y * 0.5f;

        float minX = center.x - halfX;
        float maxX = center.x + halfX;
        float minZ = center.z - halfZ;
        float maxZ = center.z + halfZ;

        for (float x = minX; x <= maxX; x += CellSize)
        {
            Gizmos.DrawLine(
                new Vector3(x, center.y + 0.05f, minZ),
                new Vector3(x, center.y + 0.05f, maxZ)
            );
        }

        for (float z = minZ; z <= maxZ; z += CellSize)
        {
            Gizmos.DrawLine(
                new Vector3(minX, center.y + 0.05f, z),
                new Vector3(maxX, center.y + 0.05f, z)
            );
        }
    }
}