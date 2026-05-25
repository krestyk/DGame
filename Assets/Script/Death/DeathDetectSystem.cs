using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(ServerGameplayFixedGroup))]
public partial struct DeathDetectSystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        // ÑNÑu ÑyÑÉÑÅÑÄÑ|ÑéÑxÑÖÑuÑ} BeginSimulation ECB.
        // ÑNÑpÑ} Ñ~ÑÖÑwÑ~ÑÄ ÑÅÑÇÑyÑ}ÑuÑ~ÑyÑÑÑé DeathEvent Ñy DeathProcessedTag ÑÉÑÇÑpÑxÑÖ.
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        EntityCommandBuffer ecb = new EntityCommandBuffer(Allocator.Temp);

        foreach (var (health, transform, entity) in SystemAPI
                     .Query<RefRO<Health>, RefRO<LocalTransform>>()
                     .WithNone<DeathTag>()
                     .WithEntityAccess())
        {
            if (health.ValueRO.Value > 0f)
                continue;

            Entity eventEntity = ecb.CreateEntity();

            ecb.AddComponent(eventEntity, new DeathEvent
            {
                deadEntity = entity,
                position = transform.ValueRO.Position
            });

            ecb.AddComponent<DeathTag>(entity);
        }

        ecb.Playback(state.EntityManager);
        ecb.Dispose();
    }
}