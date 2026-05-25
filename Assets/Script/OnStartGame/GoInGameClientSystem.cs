using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;
using Unity.Physics;
using Unity.Transforms;
using UnityEngine;



public struct GoInGameRequest : IRpcCommand
{

}

[WorldSystemFilter(WorldSystemFilterFlags.ClientSimulation)]
public partial struct JoinLobbyClientSystem : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<BeginSimulationEntityCommandBufferSystem.Singleton>();
        state.RequireForUpdate<NetworkId>();
        state.RequireForUpdate<LobbyPlayerSpawner>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {

        var ecb = SystemAPI
            .GetSingleton<BeginSimulationEntityCommandBufferSystem.Singleton>()
            .CreateCommandBuffer(state.WorldUnmanaged);

        foreach (var (_, connectionEntity) in SystemAPI
                     .Query<RefRO<NetworkId>>()
                     .WithNone<NetworkStreamInGame>()
                     .WithEntityAccess())
        {
            ecb.AddComponent<NetworkStreamInGame>(connectionEntity);

            var request = ecb.CreateEntity();
            ecb.AddComponent<GoInGameRequest>(request);
            ecb.AddComponent(request, new SendRpcCommandRequest
            {
                TargetConnection = connectionEntity
            });
        }
    }
}