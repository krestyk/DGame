using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

public class EnemyAuthoring : MonoBehaviour
{
    [Header("Stats")]
    public float Health = 30f;
    public float MoveSpeed = 3f;

    [Header("Aggro")]
    public float AggroRadius = 8f;

    [Header("Allowed Movement")]
    public bool AllowInstantChase = true;
    public bool AllowAggroOnDistance = true;
    public bool AllowWander = false;
    public bool AllowStationary = false;
}

public class EnemyBaker : Baker<EnemyAuthoring>
{
    public override void Bake(EnemyAuthoring authoring)
    {
        Entity entity = GetEntity(TransformUsageFlags.Dynamic);

        AddComponent<EnemyTag>(entity);

        AddComponent(entity, new Health
        {
            Value = authoring.Health,
            MaxValue = authoring.Health
        });

        AddComponent(entity, new SeparationBody
        {
            Radius = 0.7f,
            Strength = 4f,
        });

        AddComponent(entity, new MoveSpeed
        {
            moveSpeed = authoring.MoveSpeed
        });

        AddComponent(entity, new Team
        {
            Value = 2
        });

        AddComponent(entity, new SpatialTarget
        {
            Layer = SpatialLayer.Enemy
        });

        AddComponent(entity, new TargetEntity
        {
            Value = Entity.Null
        });

        AddComponent(entity, new EnemyAggroRadius
        {
            Value = authoring.AggroRadius
        });

        AddComponent(entity, new AllowedEnemyMovement
        {
            AllowInstantChase = authoring.AllowInstantChase,
            AllowAggroOnDistance = authoring.AllowAggroOnDistance,
            AllowWander = authoring.AllowWander,
            AllowStationary = authoring.AllowStationary
        });

        AddComponent(entity, new EnemyWanderData
        {
            Direction = float3.zero,
            ChangeDirectionTimer = 0f
        });

        AddComponent<InstantChaseMovement>(entity);
        SetComponentEnabled<InstantChaseMovement>(entity, false);

        AddComponent<AggroOnDistanceMovement>(entity);
        SetComponentEnabled<AggroOnDistanceMovement>(entity, false);

        AddComponent<WanderMovement>(entity);
        SetComponentEnabled<WanderMovement>(entity, false);

        AddComponent<StationaryMovement>(entity);
        SetComponentEnabled<StationaryMovement>(entity, false);
    }
}