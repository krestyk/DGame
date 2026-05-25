using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(ServerGameplayFixedGroup))]
[UpdateBefore(typeof(ProjectileHitSystem))]
public partial struct SpatialGridBuildSystem : ISystem
{
    private EntityQuery _targetQuery;

    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<SpatialGridConfig>();

        _targetQuery = new EntityQueryBuilder(Allocator.Temp)
            .WithAll<SpatialTarget, Team, LocalTransform>()
            .WithNone<Prefab>()
            .Build(ref state);

        state.RequireForUpdate(_targetQuery);
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        Entity gridEntity = SystemAPI.GetSingletonEntity<SpatialGridConfig>();
        SpatialGridConfig config = SystemAPI.GetSingleton<SpatialGridConfig>();

        DynamicBuffer<SpatialGridEntryElement> entries =
            SystemAPI.GetBuffer<SpatialGridEntryElement>(gridEntity);

        DynamicBuffer<SpatialGridCellRangeElement> ranges =
            SystemAPI.GetBuffer<SpatialGridCellRangeElement>(gridEntity);

        int targetCount = _targetQuery.CalculateEntityCount();

        entries.Clear();
        ranges.Clear();

        if (targetCount == 0)
            return;

        entries.ResizeUninitialized(targetCount);

        // peredaem ref state, potomu chto vnutri est SystemAPI.Query
        FillEntries(ref state, config, entries);

        NativeArray<SpatialGridEntryElement> entriesArray = entries.AsNativeArray();

        entriesArray.Sort(new SpatialGridEntryComparer());

        BuildRanges(entriesArray, ranges);
    }

    private void FillEntries(
     ref SystemState state,
     SpatialGridConfig config,
     DynamicBuffer<SpatialGridEntryElement> entries)
    {
        int index = 0;

        foreach (var (target, team, transform, entity) in SystemAPI
                     .Query<RefRO<SpatialTarget>, RefRO<Team>, RefRO<LocalTransform>>()
                     .WithNone<Prefab>()
                     .WithEntityAccess())
        {
            float3 position = transform.ValueRO.Position;

            int2 cell = SpatialSearchUtility.WorldToCell(position, config.CellSize);
            int hash = SpatialSearchUtility.HashCell(cell);

            entries[index] = new SpatialGridEntryElement
            {
                CellHash = hash,
                Entry = new SpatialGridEntry
                {
                    Entity = entity,
                    Position = position,
                    Layer = target.ValueRO.Layer,
                    Team = team.ValueRO.Value
                }
            };

            index++;
        }
    }

    private static void BuildRanges(
        NativeArray<SpatialGridEntryElement> entries,
        DynamicBuffer<SpatialGridCellRangeElement> ranges)
    {
        int start = 0;
        int currentHash = entries[0].CellHash;

        for (int i = 1; i < entries.Length; i++)
        {
            int nextHash = entries[i].CellHash;

            if (nextHash == currentHash)
                continue;

            ranges.Add(new SpatialGridCellRangeElement
            {
                CellHash = currentHash,
                Start = start,
                Count = i - start
            });

            start = i;
            currentHash = nextHash;
        }

        // Dobavlyaem poslednyuyu kletku
        ranges.Add(new SpatialGridCellRangeElement
        {
            CellHash = currentHash,
            Start = start,
            Count = entries.Length - start
        });
    }

    private struct SpatialGridEntryComparer : System.Collections.Generic.IComparer<SpatialGridEntryElement>
    {
        public int Compare(SpatialGridEntryElement a, SpatialGridEntryElement b)
        {
            if (a.CellHash < b.CellHash)
                return -1;

            if (a.CellHash > b.CellHash)
                return 1;

            return 0;
        }
    }
}