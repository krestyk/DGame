using Unity.Burst;
using Unity.Collections;
using Unity.Entities;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(ServerGameplayFixedGroup))]
[UpdateAfter(typeof(DeathDetectSystem))]
public partial struct DeathCleanupSystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<DeathEvent>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        EntityCommandBuffer ecb = new EntityCommandBuffer(Allocator.Temp);

        foreach (var (deathEvent, eventEntity) in SystemAPI
                     .Query<RefRO<DeathEvent>>()
                     .WithEntityAccess())
        {
            Entity deadEntity = deathEvent.ValueRO.deadEntity;

            if (deadEntity != Entity.Null && SystemAPI.Exists(deadEntity))
                ecb.DestroyEntity(deadEntity);

            ecb.DestroyEntity(eventEntity);
        }

        ecb.Playback(state.EntityManager);
        ecb.Dispose();
    }
}