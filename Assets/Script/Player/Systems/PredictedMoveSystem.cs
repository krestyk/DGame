using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;
using Unity.Transforms;

[WorldSystemFilter(WorldSystemFilterFlags.ClientSimulation | WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(PredictedSimulationSystemGroup))]
public partial struct PredictedMoveSystem : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<MoveSpeed>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        float deltaTime = SystemAPI.Time.DeltaTime;

        foreach (var (input, speed, transform) in SystemAPI
                     .Query<RefRO<MoveInput>, RefRO<MoveSpeed>, RefRW<LocalTransform>>()
                     .WithAll<Simulate>())
        {
            float3 direction = new float3(input.ValueRO.Move.x, 0f, input.ValueRO.Move.y);
            transform.ValueRW.Position += direction * speed.ValueRO.moveSpeed * deltaTime;
        }
    }
}