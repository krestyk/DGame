using Unity.Burst;
using Unity.Collections;
using Unity.Entities;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(ServerGameplayFixedGroup))]
[UpdateAfter(typeof(CriticalDamageSystem))]
[UpdateBefore(typeof(DamageSystem))]
public partial struct FinalizeDamageSystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<BeginSimulationEntityCommandBufferSystem.Singleton>();

        EntityQuery query = new EntityQueryBuilder(Allocator.Temp)
            .WithAll<PendingDamageEvent>()
            .Build(ref state);

        state.RequireForUpdate(query);
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        EntityCommandBuffer ecb = SystemAPI
            .GetSingleton<BeginSimulationEntityCommandBufferSystem.Singleton>()
            .CreateCommandBuffer(state.WorldUnmanaged);

        foreach (var (pending, pendingEntity) in SystemAPI
                     .Query<RefRO<PendingDamageEvent>>()
                     .WithEntityAccess())
        {
            Entity damageEvent = ecb.CreateEntity();


            // Perenosim finalniy damage i flag crita posle vseh modifikatorov.
            ecb.AddComponent(damageEvent, new DamageEvent
            {
                Source = pending.ValueRO.Source,
                Target = pending.ValueRO.Target,
                Damage = pending.ValueRO.Damage,
                IsCritical = pending.ValueRO.IsCritical
            });

            ecb.DestroyEntity(pendingEntity);
        }
    }
}