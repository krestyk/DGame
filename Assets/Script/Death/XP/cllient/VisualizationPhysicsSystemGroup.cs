using Unity.Core;
using Unity.Entities;
using Unity.NetCode;
using Unity.Physics;
using Unity.Physics.Systems;

[WorldSystemFilter(WorldSystemFilterFlags.ClientSimulation)]
[UpdateInGroup(typeof(FixedStepSimulationSystemGroup))]
public partial class VisualizationPhysicsSystemGroup : CustomPhysicsSystemGroup
{
    public VisualizationPhysicsSystemGroup() : base(1, true)
    {
    }
}


[WorldSystemFilter(WorldSystemFilterFlags.ClientSimulation)]
[UpdateInGroup(typeof(InitializationSystemGroup))]
public partial class ForcePhysicsInitializationIfNotConnect : SystemBase
{
    protected override void OnUpdate()
    {
        if (!SystemAPI.HasSingleton<SimulationSingleton>())
            return;

        if (SystemAPI.GetSingleton<SimulationSingleton>().Type == SimulationType.NoPhysics)
        {
            World.PushTime(new TimeData(0.0, 0f));
            World.GetExistingSystem<PhysicsSystemGroup>().Update(World.Unmanaged);
            World.PopTime();

            Enabled = false;
        }
    }
}