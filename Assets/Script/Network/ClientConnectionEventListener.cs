using Unity.Entities;
using Unity.NetCode;
using UnityEngine;

using NetcodeConnectionState = Unity.NetCode.ConnectionState;

[WorldSystemFilter(WorldSystemFilterFlags.ClientSimulation)]
[UpdateAfter(typeof(NetworkReceiveSystemGroup))]
public partial struct ClientConnectionEventListener : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<NetworkStreamDriver>();
    }

    public void OnUpdate(ref SystemState state)
    {
        var connectionEvents = SystemAPI
            .GetSingleton<NetworkStreamDriver>()
            .ConnectionEventsForTick;

        foreach (var evt in connectionEvents)
        {
            Debug.Log($"[{state.WorldUnmanaged.Name}] {evt.ToFixedString()}!");

            if (evt.State == NetcodeConnectionState.State.Disconnected)
            {
                SessionResetControllerMono.Instance?.RequestResetFromEcs("Disconnected");
                break;
            }
        }
    }
}