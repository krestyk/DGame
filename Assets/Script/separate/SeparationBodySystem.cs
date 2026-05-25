using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(ServerGameplayFixedGroup))]
[UpdateAfter(typeof(SpatialGridBuildSystem))]
[UpdateBefore(typeof(ProjectileHitSystem))]
public partial struct SeparationBodySystem : ISystem
{
    private float _timer;

    private const float UpdateInterval = 0.1f;
    private const int MaxCandidates = 8;

    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<SpatialGridConfig>();

        EntityQuery query = new EntityQueryBuilder(Allocator.Temp)
            .WithAll<SeparationBody>()
            .WithAll<LocalTransform>()
            .Build(ref state);

        state.RequireForUpdate(query);
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        _timer -= SystemAPI.Time.DeltaTime;

        if (_timer > 0f)
            return;

        _timer = UpdateInterval;

        Entity gridEntity = SystemAPI.GetSingletonEntity<SpatialGridConfig>();
        SpatialGridConfig config = SystemAPI.GetSingleton<SpatialGridConfig>();

        DynamicBuffer<SpatialGridEntryElement> entriesBuffer =
            SystemAPI.GetBuffer<SpatialGridEntryElement>(gridEntity);

        DynamicBuffer<SpatialGridCellRangeElement> rangesBuffer =
            SystemAPI.GetBuffer<SpatialGridCellRangeElement>(gridEntity);

        if (entriesBuffer.Length == 0 || rangesBuffer.Length == 0)
            return;

        NativeArray<SpatialGridEntryElement> entries = entriesBuffer.AsNativeArray();
        NativeArray<SpatialGridCellRangeElement> ranges = rangesBuffer.AsNativeArray();

        NativeList<SpatialGridEntry> candidates =
            new NativeList<SpatialGridEntry>(Allocator.Temp);

        foreach (var (separation, transform, entity) in SystemAPI
                     .Query<RefRO<SeparationBody>, RefRW<LocalTransform>>()
                     .WithEntityAccess())
        {
            candidates.Clear();

            float3 selfPosition = transform.ValueRO.Position;
            float selfRadius = separation.ValueRO.Radius;

            float searchRadius = selfRadius * 2f;

            // Ishem sosedey cherez noviy buffer-grid
            SpatialSearchUtility.FindInRadiusAnyLayer(
                entries,
                ranges,
                selfPosition,
                searchRadius,
                config.CellSize,
                ref candidates
            );

            float3 push = float3.zero;

            int count = math.min(candidates.Length, MaxCandidates);

            for (int i = 0; i < count; i++)
            {
                SpatialGridEntry other = candidates[i];

                if (other.Entity == entity)
                    continue;

                float3 toSelf = selfPosition - other.Position;
                toSelf.y = 0f;

                float distSq = math.lengthsq(toSelf);

                if (distSq < 0.0001f)
                {
                    toSelf = new float3(1f, 0f, 0f);
                    distSq = 0.0001f;
                }

                float distance = math.sqrt(distSq);
                float desiredDistance = selfRadius * 2f;

                if (distance >= desiredDistance)
                    continue;

                float overlap = desiredDistance - distance;
                float3 direction = toSelf / distance;

                // Nakaplivaem ottalkivanie ot sosedey
                push += direction * overlap;
            }

            if (math.lengthsq(push) < 0.0001f)
                continue;

            float3 finalPush = push * separation.ValueRO.Strength * UpdateInterval;

            transform.ValueRW.Position += finalPush;
        }

        candidates.Dispose();
    }
}