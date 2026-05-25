using Unity.Burst;
using Unity.Entities;
using Unity.NetCode;

public struct SelectCharacterRpc : IRpcCommand
{
    public int CharacterId;
}

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(LobbyFlowGroup))]
public partial struct SelectCharacterServerSystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<BeginSimulationEntityCommandBufferSystem.Singleton>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        EntityCommandBuffer ecb = SystemAPI
            .GetSingleton<BeginSimulationEntityCommandBufferSystem.Singleton>()
            .CreateCommandBuffer(state.WorldUnmanaged);

        foreach (var (rpc, receiveRequest, rpcEntity) in SystemAPI
                     .Query<RefRO<SelectCharacterRpc>, RefRO<ReceiveRpcCommandRequest>>()
                     .WithEntityAccess())
        {
            Entity sourceConnection = receiveRequest.ValueRO.SourceConnection;

            if (!SystemAPI.HasComponent<NetworkId>(sourceConnection))
            {
                ecb.DestroyEntity(rpcEntity);
                continue;
            }

            int networkId = SystemAPI.GetComponent<NetworkId>(sourceConnection).Value;
            int selectedCharacterId = rpc.ValueRO.CharacterId;

            if (selectedCharacterId < 0 || selectedCharacterId > 2)
            {
                ecb.DestroyEntity(rpcEntity);
                continue;
            }

            foreach (RefRW<LobbyPlayer> lobbyPlayer in SystemAPI.Query<RefRW<LobbyPlayer>>())
            {
                if (lobbyPlayer.ValueRO.OwnerNetworkId != networkId)
                    continue;

                lobbyPlayer.ValueRW.CharacterId = selectedCharacterId;
                lobbyPlayer.ValueRW.Ready = false;

                break;
            }

            ecb.DestroyEntity(rpcEntity);
        }
    }
}