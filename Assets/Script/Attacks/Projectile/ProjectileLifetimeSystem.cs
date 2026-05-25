using Unity.Burst;
using Unity.Collections;
using Unity.Entities;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(ServerGameplayFixedGroup))]
[UpdateAfter(typeof(ProjectileMoveSystem))]
public partial struct ProjectileLifetimeSystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<BeginSimulationEntityCommandBufferSystem.Singleton>();

        var query = new EntityQueryBuilder(Allocator.Temp)
            .WithAll<ServerProjectileTag, ProjectileLifetime>()
            .Build(ref state);

        state.RequireForUpdate(query);
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        float deltaTime = SystemAPI.Time.DeltaTime;

        var ecb = SystemAPI
            .GetSingleton<BeginSimulationEntityCommandBufferSystem.Singleton>()
            .CreateCommandBuffer(state.WorldUnmanaged);

        foreach (var (lifetime, entity) in SystemAPI
                     .Query<RefRW<ProjectileLifetime>>()
                     .WithAll<ServerProjectileTag>()
                     .WithEntityAccess())
        {
            // Udalyaem pulyu, kogda zakonchilos vremya zhizni
            lifetime.ValueRW.Value -= deltaTime;

            if (lifetime.ValueRO.Value > 0f)
                continue;

            ecb.DestroyEntity(entity);
        }
    }
}