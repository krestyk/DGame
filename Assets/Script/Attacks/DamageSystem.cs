using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(ServerGameplayFixedGroup))]
[UpdateAfter(typeof(FinalizeDamageSystem))]
public partial struct DamageSystem : ISystem
{
    private ComponentLookup<Health> _healthLookup;
    private ComponentLookup<LocalTransform> _transformLookup;
    private ComponentLookup<HitReactCounter> _hitReactLookup;

    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<BeginSimulationEntityCommandBufferSystem.Singleton>();

        EntityQuery query = new EntityQueryBuilder(Allocator.Temp)
            .WithAll<DamageEvent>()
            .Build(ref state);

        state.RequireForUpdate(query);

        _healthLookup = state.GetComponentLookup<Health>(false);
        _transformLookup = state.GetComponentLookup<LocalTransform>(true);
        _hitReactLookup = state.GetComponentLookup<HitReactCounter>(false);
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        _healthLookup.Update(ref state);
        _transformLookup.Update(ref state);
        _hitReactLookup.Update(ref state);

        EntityCommandBuffer ecb = SystemAPI
            .GetSingleton<BeginSimulationEntityCommandBufferSystem.Singleton>()
            .CreateCommandBuffer(state.WorldUnmanaged);

        foreach ((RefRO<DamageEvent> damageEvent, Entity eventEntity) in SystemAPI
                     .Query<RefRO<DamageEvent>>()
                     .WithEntityAccess())
        {
            Entity target = damageEvent.ValueRO.Target;

            if (!_healthLookup.HasComponent(target))
            {
                ecb.DestroyEntity(eventEntity);
                continue;
            }

            Health health = _healthLookup[target];
            health.Value -= damageEvent.ValueRO.Damage;
            _healthLookup[target] = health;

            // ÑRÑuÑÑÑuÑrÑÄÑz ÑÉÑyÑsÑ~ÑpÑ| ÑtÑ|Ñë ÑrÑÉÑuÑá Ñ{Ñ|ÑyÑuÑ~ÑÑÑÄÑr:
            // "ÑèÑÑÑp ÑÉÑÖÑãÑ~ÑÄÑÉÑÑÑé ÑÅÑÄÑ|ÑÖÑâÑyÑ|Ñp ÑÖÑÇÑÄÑ~, ÑxÑpÑÅÑÖÑÉÑÑÑy hit flash".
            if (_hitReactLookup.HasComponent(target))
            {
                HitReactCounter counter = _hitReactLookup[target];
                counter.Value++;
                _hitReactLookup[target] = counter;
            }

            if (_transformLookup.HasComponent(target))
            {
                LocalTransform targetTransform = _transformLookup[target];

                Entity numberEvent = ecb.CreateEntity();

                ecb.AddComponent(numberEvent, new DamageNumberEvent
                {
                    Damage = damageEvent.ValueRO.Damage,
                    Position = targetTransform.Position,
                    IsCritical = damageEvent.ValueRO.IsCritical
                });
            }

            ecb.DestroyEntity(eventEntity);
        }
    }
}