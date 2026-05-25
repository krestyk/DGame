using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

public class BloodPaintSurfaceAuthoring : MonoBehaviour
{
    [Header("World Area XZ")]
    public Vector2 worldMinXZ = new Vector2(-25f, -25f);
    public Vector2 worldMaxXZ = new Vector2(25f, 25f);

    [Header("Paint")]
    public int textureSize = 512;
    public int brushRadius = 10;

    [Header("Material")]
    public string texturePropertyName = "_BaseMap";
    public Color baseColor = new Color(0.55f, 0.52f, 0.49f, 1f);
    public Color bloodColor = new Color(0.45f, 0.02f, 0.02f, 1f);

    private class Baker : Baker<BloodPaintSurfaceAuthoring>
    {
        public override void Bake(BloodPaintSurfaceAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);

            AddComponent<BloodSurfaceTag>(entity);

            AddComponent(entity, new BloodPaintSurface
            {
                WorldMinXZ = new float2(authoring.worldMinXZ.x, authoring.worldMinXZ.y),
                WorldMaxXZ = new float2(authoring.worldMaxXZ.x, authoring.worldMaxXZ.y),
                TextureSize = math.max(32, authoring.textureSize),
                BrushRadius = math.max(1, authoring.brushRadius)
            });

            Renderer renderer = authoring.GetComponent<Renderer>();

            if (renderer != null && renderer.sharedMaterial != null)
            {
                AddComponentObject(entity, new BloodPaintSurfaceRuntime
                {
                    Material = renderer.sharedMaterial,
                    TexturePropertyName = authoring.texturePropertyName,
                    BaseColor = authoring.baseColor,
                    BloodColor = authoring.bloodColor
                });
            }
        }
    }
}

public class BloodPaintSurfaceRuntime : IComponentData
{
    public Material Material;
    public string TexturePropertyName;

    public Color BaseColor;
    public Color BloodColor;

    public Texture2D Texture;
    public Color[] Pixels;

    public readonly System.Collections.Generic.List<BloodStamp> Stamps = new();
}

public struct BloodStamp
{
    public Vector2 Uv;
    public double Time;
    public int Radius;
}