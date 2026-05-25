using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(ServerGameplayFixedGroup))]
[UpdateAfter(typeof(SpatialGridBuildSystem))]
public partial struct ProjectileHitSystem : ISystem
{
    private ComponentLookup<LocalTransform> _transformLookup;
    private ComponentLookup<HurtBox> _hurtboxLookup;
    private ComponentLookup<ProjectileOwner> _projectileOwnerLookup;

    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<BeginSimulationEntityCommandBufferSystem.Singleton>();
        state.RequireForUpdate<SpatialGridConfig>();

        EntityQuery projectileQuery = new EntityQueryBuilder(Allocator.Temp)
            .WithAll<ServerProjectileTag, LocalTransform, HitBox, ProjectileOwner>()
            .Build(ref state);

        state.RequireForUpdate(projectileQuery);

        _transformLookup = state.GetComponentLookup<LocalTransform>(true);
        _hurtboxLookup = state.GetComponentLookup<HurtBox>(true);
        _projectileOwnerLookup = state.GetComponentLookup<ProjectileOwner>(true);
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        _transformLookup.Update(ref state);
        _hurtboxLookup.Update(ref state);
        _projectileOwnerLookup.Update(ref state);

        // Grid nahodit kandidatov ryadom no ne reshaet hit polnostyu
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

        EntityCommandBuffer ecb = SystemAPI
            .GetSingleton<BeginSimulationEntityCommandBufferSystem.Singleton>()
            .CreateCommandBuffer(state.WorldUnmanaged);

        NativeList<SpatialGridEntry> candidates =
            new NativeList<SpatialGridEntry>(Allocator.Temp);

        foreach (var (projectileTransform, projectileHitbox, projectileEntity) in SystemAPI
                     .Query<RefRO<LocalTransform>, RefRO<HitBox>>()
                     .WithAll<ServerProjectileTag, ProjectileOwner>()
                     .WithEntityAccess())
        {
            candidates.Clear();

            ProjectileOwner owner = _projectileOwnerLookup[projectileEntity];

            float3 projectileCenter =
                projectileTransform.ValueRO.Position + projectileHitbox.ValueRO.Offset;

            float2 projectileSize = projectileHitbox.ValueRO.Size;

            float searchRadius = math.max(projectileSize.x, projectileSize.y) + config.CellSize;

            // Ishem vragov ryadom s puley cherez noviy buffer-grid
            SpatialSearchUtility.FindInRadius(
                entries,
                ranges,
                projectileCenter,
                searchRadius,
                config.CellSize,
                SpatialLayer.Enemy,
                ignoreTeam: 1,
                ref candidates
            );

            for (int i = 0; i < candidates.Length; i++)
            {
                Entity enemyEntity = candidates[i].Entity;

                if (!_transformLookup.HasComponent(enemyEntity))
                    continue;

                if (!_hurtboxLookup.HasComponent(enemyEntity))
                    continue;

                LocalTransform enemyTransform = _transformLookup[enemyEntity];
                HurtBox enemyHurtbox = _hurtboxLookup[enemyEntity];

                float3 enemyCenter = enemyTransform.Position + enemyHurtbox.Offset;
                float2 enemySize = enemyHurtbox.Size;

                if (!BoxesOverlapXZ(projectileCenter, projectileSize, enemyCenter, enemySize))
                    continue;

                Entity hitEvent = ecb.CreateEntity();

                ecb.AddComponent(hitEvent, new ProjectileHitEvent
                {
                    Projectile = projectileEntity,
                    Target = enemyEntity,
                    Source = owner.Value,
                    HitPosition = enemyCenter
                });

                // Odna pulya poka popadaet tolko v odnogo vraga
                break;
            }
        }

        candidates.Dispose();
    }

    private static bool BoxesOverlapXZ(
        float3 aCenter,
        float2 aSize,
        float3 bCenter,
        float2 bSize)
    {
        float aHalfX = aSize.x * 0.5f;
        float aHalfZ = aSize.y * 0.5f;

        float bHalfX = bSize.x * 0.5f;
        float bHalfZ = bSize.y * 0.5f;

        bool overlapX = math.abs(aCenter.x - bCenter.x) <= aHalfX + bHalfX;
        bool overlapZ = math.abs(aCenter.z - bCenter.z) <= aHalfZ + bHalfZ;

        return overlapX && overlapZ;
    }
}