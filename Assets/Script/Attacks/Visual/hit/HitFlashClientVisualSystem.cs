using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Rendering;

[WorldSystemFilter(WorldSystemFilterFlags.ClientSimulation)]
[UpdateInGroup(typeof(SimulationSystemGroup))]
public partial struct HitFlashClientVisualSystem : ISystem
{
    private ComponentLookup<URPMaterialPropertyBaseColor> _baseColorLookup;

    public void OnCreate(ref SystemState state)
    {
        _baseColorLookup = state.GetComponentLookup<URPMaterialPropertyBaseColor>(false);
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        float dt = SystemAPI.Time.DeltaTime;

        _baseColorLookup.Update(ref state);

        foreach ((RefRO<HitReactCounter> counter,
                     RefRO<HitFlashVisualLink> link,
                     RefRW<HitFlashRuntime> runtime,
                     RefRW<HitReactClientState> clientState)
                 in SystemAPI.Query<
                     RefRO<HitReactCounter>,
                     RefRO<HitFlashVisualLink>,
                     RefRW<HitFlashRuntime>,
                     RefRW<HitReactClientState>>())
        {
            if (counter.ValueRO.Value != clientState.ValueRO.LastSeenCounter)
            {
                clientState.ValueRW.LastSeenCounter = counter.ValueRO.Value;
                runtime.ValueRW.TimeLeft = runtime.ValueRO.Duration;
            }

            float alpha = 0f;

            if (runtime.ValueRO.TimeLeft > 0f)
            {
                runtime.ValueRW.TimeLeft -= dt;
                alpha = math.saturate(runtime.ValueRO.TimeLeft / runtime.ValueRO.Duration);
            }

            Entity overlay = link.ValueRO.OverlayEntity;

            if (!_baseColorLookup.HasComponent(overlay))
                continue;

            _baseColorLookup[overlay] = new URPMaterialPropertyBaseColor
            {
                Value = new float4(1f, 1f, 1f, alpha)
            };
        }
    }
}