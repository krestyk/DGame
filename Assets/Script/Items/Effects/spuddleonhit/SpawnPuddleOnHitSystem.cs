using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(ServerGameplayFixedGroup))]
[UpdateAfter(typeof(ProjectileHitSystem))]
[UpdateBefore(typeof(DamageSystem))]
public partial struct SpawnPuddleOnHitSystem : ISystem
{
    private ComponentLookup<SpawnPuddleOnHitBonus> _puddleBonusLookup;
    private ComponentLookup<LocalTransform> _transformLookup;

    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<BeginSimulationEntityCommandBufferSystem.Singleton>();
        state.RequireForUpdate<GamePrefabRegistry>();

        EntityQuery query = new EntityQueryBuilder(Allocator.Temp)
            .WithAll<ProjectileHitEvent>()
            .Build(ref state);

        state.RequireForUpdate(query);

        _puddleBonusLookup = state.GetComponentLookup<SpawnPuddleOnHitBonus>(true);
        _transformLookup = state.GetComponentLookup<LocalTransform>(true);
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        _puddleBonusLookup.Update(ref state);
        _transformLookup.Update(ref state);

        GamePrefabRegistry prefabRegistry = SystemAPI.GetSingleton<GamePrefabRegistry>();

        EntityCommandBuffer ecb = SystemAPI
            .GetSingleton<BeginSimulationEntityCommandBufferSystem.Singleton>()
            .CreateCommandBuffer(state.WorldUnmanaged);

        uint seed = (uint)(SystemAPI.Time.ElapsedTime * 100000.0) + 1u;
        Random random = new Random(seed);

        foreach (RefRO<ProjectileHitEvent> hit in SystemAPI.Query<RefRO<ProjectileHitEvent>>())
        {
            Entity source = hit.ValueRO.Source;

            if (source == Entity.Null)
                continue;

            if (!_puddleBonusLookup.HasComponent(source))
                continue;

            if (prefabRegistry.PuddlePrefab == Entity.Null)
                continue;

            SpawnPuddleOnHitBonus bonus = _puddleBonusLookup[source];

            float chance = math.saturate(bonus.Chance);

            if (random.NextFloat() > chance)
                continue;

            Entity puddleEntity = ecb.Instantiate(prefabRegistry.PuddlePrefab);

            float3 position = hit.ValueRO.HitPosition;
            position.y = 0.03f;

            LocalTransform puddleTransform;

            if (_transformLookup.HasComponent(prefabRegistry.PuddlePrefab))
            {
                puddleTransform = _transformLookup[prefabRegistry.PuddlePrefab];
                puddleTransform.Position = position;
                puddleTransform.Scale = 0f;
            }
            else
            {
                puddleTransform = LocalTransform.FromPosition(position);
                puddleTransform.Scale = 0f;
            }

            ecb.SetComponent(puddleEntity, puddleTransform);

            ecb.AddComponent(puddleEntity, new PeriodicDamageArea
            {
                Source = source,

                DamagePerTick = bonus.DamagePerTick,
                Radius = bonus.Radius,

                TickTimer = 0f,
                TickInterval = math.max(0.05f, bonus.TickInterval),

                Lifetime = bonus.Lifetime
            });

            ecb.AddComponent(puddleEntity, new PuddleVisualSpawn
            {
                CurrentTime = 0f,
                SpawnTime = 0.2f,
                TargetScale = bonus.Radius * 2f,
                RotationSpeed = 20f
            });
        }
    }
}