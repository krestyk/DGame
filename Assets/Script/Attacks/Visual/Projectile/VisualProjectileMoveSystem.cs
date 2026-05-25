using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;

[WorldSystemFilter(WorldSystemFilterFlags.ClientSimulation)]

public partial struct VisualProjectileMoveSystem : ISystem
{
    public void OnUpdate(ref SystemState state)
    {
        float deltaTime = SystemAPI.Time.DeltaTime;
        var ecb = new EntityCommandBuffer(Allocator.Temp);

        foreach (var (velocity, lifetime, transform, entity) in SystemAPI
                     .Query<RefRO<VisualProjectileVelocity>, RefRW<VisualProjectileLifetime>, RefRW<LocalTransform>>()
                     .WithAll<VisualProjectileTag>()
                     .WithEntityAccess())
        {
            transform.ValueRW.Position += velocity.ValueRO.Value * deltaTime;
            lifetime.ValueRW.Value -= deltaTime;

            if (lifetime.ValueRO.Value <= 0f)
                ecb.DestroyEntity(entity);
        }

        ecb.Playback(state.EntityManager);
        ecb.Dispose();
    }
}