using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(ServerGameplayFixedGroup))]
public partial struct ProjectileMoveSystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        var query = new EntityQueryBuilder(Allocator.Temp)
            .WithAll<ServerProjectileTag, ProjectileVelocity, LocalTransform>()
            .Build(ref state);

        state.RequireForUpdate(query);
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        float deltaTime = SystemAPI.Time.DeltaTime;

        foreach (var (velocity, transform) in SystemAPI
                     .Query<RefRO<ProjectileVelocity>, RefRW<LocalTransform>>()
                     .WithAll<ServerProjectileTag>())
        {
            // Dvigaem server pulyu po napravleniyu
            transform.ValueRW.Position += velocity.ValueRO.Value * deltaTime;
        }
    }
}