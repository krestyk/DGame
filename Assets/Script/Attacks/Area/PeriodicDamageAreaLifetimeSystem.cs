using Unity.Burst;
using Unity.Collections;
using Unity.Entities;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(ServerGameplayFixedGroup))]
public partial struct PeriodicDamageAreaLifetimeSystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        var query = new EntityQueryBuilder(Allocator.Temp)
            .WithAll<PeriodicDamageArea>()
            .Build(ref state);

        state.RequireForUpdate(query);
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        float deltaTime = SystemAPI.Time.DeltaTime;

        EntityCommandBuffer ecb = new EntityCommandBuffer(Allocator.Temp);

        foreach (var (area, areaEntity) in SystemAPI
                     .Query<RefRW<PeriodicDamageArea>>()
                     .WithEntityAccess())
        {
            area.ValueRW.Lifetime -= deltaTime;

            if (area.ValueRO.Lifetime > 0f)
                continue;

            ecb.DestroyEntity(areaEntity);
        }

        ecb.Playback(state.EntityManager);
        ecb.Dispose();
    }
}