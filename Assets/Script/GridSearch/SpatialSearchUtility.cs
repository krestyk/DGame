using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;

public static class SpatialSearchUtility
{
    public static int2 WorldToCell(float3 position, float cellSize)
    {
        return new int2(
            (int)math.floor(position.x / cellSize),
            (int)math.floor(position.z / cellSize)
        );
    }

    public static int HashCell(int2 cell)
    {
        unchecked
        {
            return cell.x * 73856093 ^ cell.y * 19349663;
        }
    }

    public static void FindInRadius(
        NativeArray<SpatialGridEntryElement> entries,
        NativeArray<SpatialGridCellRangeElement> ranges,
        float3 center,
        float radius,
        float cellSize,
        SpatialLayer layer,
        int ignoreTeam,
        ref NativeList<SpatialGridEntry> results)
    {
        results.Clear();

        int2 centerCell = WorldToCell(center, cellSize);
        int cellRadius = (int)math.ceil(radius / cellSize);
        float radiusSq = radius * radius;

        for (int x = centerCell.x - cellRadius; x <= centerCell.x + cellRadius; x++)
        {
            for (int z = centerCell.y - cellRadius; z <= centerCell.y + cellRadius; z++)
            {
                int hash = HashCell(new int2(x, z));

                if (!TryFindRange(ranges, hash, out SpatialGridCellRangeElement range))
                    continue;

                AddEntriesFromRange(
                    entries,
                    range,
                    center,
                    radiusSq,
                    layer,
                    ignoreTeam,
                    ref results
                );
            }
        }
    }

    public static void FindInRadiusAnyLayer(
        NativeArray<SpatialGridEntryElement> entries,
        NativeArray<SpatialGridCellRangeElement> ranges,
        float3 center,
        float radius,
        float cellSize,
        ref NativeList<SpatialGridEntry> results)
    {
        results.Clear();

        int2 centerCell = WorldToCell(center, cellSize);
        int cellRadius = (int)math.ceil(radius / cellSize);
        float radiusSq = radius * radius;

        for (int x = centerCell.x - cellRadius; x <= centerCell.x + cellRadius; x++)
        {
            for (int z = centerCell.y - cellRadius; z <= centerCell.y + cellRadius; z++)
            {
                int hash = HashCell(new int2(x, z));

                if (!TryFindRange(ranges, hash, out SpatialGridCellRangeElement range))
                    continue;

                AddEntriesFromRangeAnyLayer(
                    entries,
                    range,
                    center,
                    radiusSq,
                    ref results
                );
            }
        }
    }

    private static void AddEntriesFromRange(
        NativeArray<SpatialGridEntryElement> entries,
        SpatialGridCellRangeElement range,
        float3 center,
        float radiusSq,
        SpatialLayer layer,
        int ignoreTeam,
        ref NativeList<SpatialGridEntry> results)
    {
        int end = range.Start + range.Count;

        for (int i = range.Start; i < end; i++)
        {
            SpatialGridEntry entry = entries[i].Entry;

            if (entry.Layer != layer)
                continue;

            if (ignoreTeam != 0 && entry.Team == ignoreTeam)
                continue;

            float distSq = math.distancesq(center, entry.Position);

            if (distSq > radiusSq)
                continue;

            results.Add(entry);
        }
    }

    private static void AddEntriesFromRangeAnyLayer(
        NativeArray<SpatialGridEntryElement> entries,
        SpatialGridCellRangeElement range,
        float3 center,
        float radiusSq,
        ref NativeList<SpatialGridEntry> results)
    {
        int end = range.Start + range.Count;

        for (int i = range.Start; i < end; i++)
        {
            SpatialGridEntry entry = entries[i].Entry;

            float distSq = math.distancesq(center, entry.Position);

            if (distSq > radiusSq)
                continue;

            results.Add(entry);
        }
    }

    private static bool TryFindRange(
        NativeArray<SpatialGridCellRangeElement> ranges,
        int cellHash,
        out SpatialGridCellRangeElement result)
    {
        int left = 0;
        int right = ranges.Length - 1;

        // Binary search, potomu chto ranges otsortirovan po CellHash
        while (left <= right)
        {
            int middle = (left + right) >> 1;
            SpatialGridCellRangeElement current = ranges[middle];

            if (current.CellHash == cellHash)
            {
                result = current;
                return true;
            }

            if (current.CellHash < cellHash)
                left = middle + 1;
            else
                right = middle - 1;
        }

        result = default;
        return false;
    }
}