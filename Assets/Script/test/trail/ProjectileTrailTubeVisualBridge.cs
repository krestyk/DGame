using System.Collections.Generic;
using Unity.Collections;
using Unity.Entities;
using Unity.NetCode;
using Unity.Transforms;
using UnityEngine;

public class ProjectileTrailTubeVisualBridge : MonoBehaviour
{
    private struct TrailPoint
    {
        public Vector3 Position;
        public float Age;
    }

    private class Trail
    {
        public GameObject Object;
        public Mesh Mesh;
        public List<TrailPoint> Points = new();

        public Vector3 LastPoint;
    }

    [Header("Trail")]
    [SerializeField] private Material trailMaterial;
    [SerializeField] private Color trailColor = new Color(0.8f, 0.2f, 1f, 1f);

    private World _clientWorld;
    private EntityManager _entityManager;
    private EntityQuery _query;

    private readonly Dictionary<Entity, Trail> _trails = new();

    private void Update()
    {
        if (!TryInit())
            return;

        UpdateTrails();
        CleanupTrails();
    }

    private bool TryInit()
    {
        if (_clientWorld != null && _clientWorld.IsCreated)
            return true;

        _clientWorld = ClientServerBootstrap.ClientWorld;

        if (_clientWorld == null || !_clientWorld.IsCreated)
            return false;

        _entityManager = _clientWorld.EntityManager;

        _query = _entityManager.CreateEntityQuery(
            ComponentType.ReadOnly<ProjectileTrailEmitter>(),
            ComponentType.ReadOnly<LocalTransform>()
        );

        return true;
    }

    private void UpdateTrails()
    {
        using NativeArray<Entity> entities = _query.ToEntityArray(Allocator.Temp);
        using NativeArray<LocalTransform> transforms = _query.ToComponentDataArray<LocalTransform>(Allocator.Temp);
        using NativeArray<ProjectileTrailEmitter> emitters = _query.ToComponentDataArray<ProjectileTrailEmitter>(Allocator.Temp);

        for (int i = 0; i < entities.Length; i++)
        {
            Entity projectile = entities[i];
            Vector3 position = transforms[i].Position;
            ProjectileTrailEmitter emitter = emitters[i];

            Trail trail = GetOrCreateTrail(projectile, position);

            UpdatePoints(trail, position, emitter);
            BuildMesh(trail, emitter);
        }
    }

    private Trail GetOrCreateTrail(Entity projectile, Vector3 startPosition)
    {
        if (_trails.TryGetValue(projectile, out Trail trail))
            return trail;

        GameObject obj = new GameObject("Projectile Trail");

        MeshFilter filter = obj.AddComponent<MeshFilter>();
        MeshRenderer renderer = obj.AddComponent<MeshRenderer>();

        Mesh mesh = new Mesh { name = "Projectile Trail Mesh" };
        filter.sharedMesh = mesh;

        Material material = trailMaterial != null
            ? new Material(trailMaterial)
            : new Material(Shader.Find("Universal Render Pipeline/Unlit"));

        material.SetColor("_BaseColor", trailColor);
        renderer.sharedMaterial = material;

        trail = new Trail
        {
            Object = obj,
            Mesh = mesh,
            LastPoint = startPosition
        };

        trail.Points.Add(new TrailPoint
        {
            Position = startPosition,
            Age = 0f
        });

        _trails.Add(projectile, trail);

        return trail;
    }

    private static void UpdatePoints(
        Trail trail,
        Vector3 projectilePosition,
        ProjectileTrailEmitter emitter)
    {
        float dt = Time.deltaTime;

        for (int i = trail.Points.Count - 1; i >= 0; i--)
        {
            TrailPoint point = trail.Points[i];
            point.Age += dt;

            if (point.Age >= emitter.PointLifetime)
                trail.Points.RemoveAt(i);
            else
                trail.Points[i] = point;
        }

        float distance = Vector3.Distance(projectilePosition, trail.LastPoint);

        if (distance >= emitter.PointMinDistance)
        {
            trail.Points.Add(new TrailPoint
            {
                Position = projectilePosition,
                Age = 0f
            });

            trail.LastPoint = projectilePosition;
        }

        while (trail.Points.Count > emitter.MaxPoints)
            trail.Points.RemoveAt(0);
    }

    private static void BuildMesh(Trail trail, ProjectileTrailEmitter emitter)
    {
        List<TrailPoint> points = trail.Points;
        Mesh mesh = trail.Mesh;

        if (points.Count < 2)
        {
            mesh.Clear();
            return;
        }

        int pointCount = points.Count;
        int ringCount = Mathf.Max(3, emitter.RingSegments);

        Vector3[] vertices = new Vector3[pointCount * ringCount];
        int[] triangles = new int[(pointCount - 1) * ringCount * 6];

        for (int i = 0; i < pointCount; i++)
        {
            float position01 = i / (float)(pointCount - 1);
            float age01 = Mathf.Clamp01(points[i].Age / emitter.PointLifetime);
            float life01 = 1f - age01;

            float radius = Mathf.Lerp(
                emitter.RadiusAtTail,
                emitter.RadiusNearProjectile,
                position01
            ) * life01;

            Vector3 direction = GetDirection(points, i);

            Vector3 right = Vector3.Cross(Vector3.up, direction).normalized;
            if (right.sqrMagnitude < 0.001f)
                right = Vector3.right;

            Vector3 up = Vector3.Cross(direction, right).normalized;

            for (int j = 0; j < ringCount; j++)
            {
                float angle = j / (float)ringCount * Mathf.PI * 2f;

                Vector3 offset =
                    right * Mathf.Cos(angle) * radius +
                    up * Mathf.Sin(angle) * radius;

                vertices[i * ringCount + j] = points[i].Position + offset;
            }
        }

        int triangleIndex = 0;

        for (int i = 0; i < pointCount - 1; i++)
        {
            for (int j = 0; j < ringCount; j++)
            {
                int a = i * ringCount + j;
                int b = i * ringCount + (j + 1) % ringCount;
                int c = (i + 1) * ringCount + j;
                int d = (i + 1) * ringCount + (j + 1) % ringCount;

                triangles[triangleIndex++] = a;
                triangles[triangleIndex++] = c;
                triangles[triangleIndex++] = b;

                triangles[triangleIndex++] = b;
                triangles[triangleIndex++] = c;
                triangles[triangleIndex++] = d;
            }
        }

        mesh.Clear();
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
    }

    private static Vector3 GetDirection(List<TrailPoint> points, int index)
    {
        if (index == 0)
            return (points[1].Position - points[0].Position).normalized;

        if (index == points.Count - 1)
            return (points[index].Position - points[index - 1].Position).normalized;

        return (points[index + 1].Position - points[index - 1].Position).normalized;
    }

    private void CleanupTrails()
    {
        List<Entity> toRemove = null;

        foreach ((Entity projectile, Trail trail) in _trails)
        {
            bool projectileExists =
                _entityManager.Exists(projectile) &&
                _entityManager.HasComponent<ProjectileTrailEmitter>(projectile);

            if (projectileExists)
                continue;

            if (trail.Object != null)
                Destroy(trail.Object);

            toRemove ??= new List<Entity>();
            toRemove.Add(projectile);
        }

        if (toRemove == null)
            return;

        for (int i = 0; i < toRemove.Count; i++)
            _trails.Remove(toRemove[i]);
    }
}