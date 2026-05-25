using UnityEngine;
using Unity.Entities;

[UpdateInGroup(typeof(SimulationSystemGroup))]
public partial class LobbyFlowGroup : ComponentSystemGroup
{

}

[UpdateInGroup(typeof(SimulationSystemGroup))]
public partial class MatchFlowGroup : ComponentSystemGroup
{

}

[UpdateInGroup(typeof(SimulationSystemGroup))]
public partial class LoadingFlowGroup : ComponentSystemGroup
{

}

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(FixedStepSimulationSystemGroup))]
public partial class ServerGameplayFixedGroup : ComponentSystemGroup
{
}