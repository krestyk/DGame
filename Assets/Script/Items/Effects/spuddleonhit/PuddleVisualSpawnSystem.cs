using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

[WorldSystemFilter(WorldSystemFilterFlags.ClientSimulation | WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(SimulationSystemGroup))]
public partial struct PuddleVisualSpawnSystem : ISystem
{
    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        float dt = SystemAPI.Time.DeltaTime;

        foreach ((RefRW<LocalTransform> transform,
                     RefRW<PuddleVisualSpawn> visual) in SystemAPI
                     .Query<RefRW<LocalTransform>, RefRW<PuddleVisualSpawn>>())
        {
            visual.ValueRW.CurrentTime += dt;

            float t = math.saturate(visual.ValueRO.CurrentTime / visual.ValueRO.SpawnTime);
            float scale = math.lerp(0f, visual.ValueRO.TargetScale, t);

            transform.ValueRW.Scale = scale;
        }
    }
}