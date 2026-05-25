using Unity.Burst;
using Unity.Entities;
using Unity.NetCode;

public struct SelectBasicAttackRpc : IRpcCommand
{
    public int BasicAttackId;
}

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(LobbyFlowGroup))]
public partial struct SelectBasicAttackServerSystem : ISystem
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
                     .Query<RefRO<SelectBasicAttackRpc>, RefRO<ReceiveRpcCommandRequest>>()
                     .WithEntityAccess())
        {
            Entity sourceConnection = receiveRequest.ValueRO.SourceConnection;

            if (!SystemAPI.HasComponent<NetworkId>(sourceConnection))
            {
                ecb.DestroyEntity(rpcEntity);
                continue;
            }

            int networkId = SystemAPI.GetComponent<NetworkId>(sourceConnection).Value;
            int selectedAttackId = rpc.ValueRO.BasicAttackId;

            if (selectedAttackId < 0)
            {
                ecb.DestroyEntity(rpcEntity);
                continue;
            }

            foreach (var (lobbyPlayer, loadout) in SystemAPI
                         .Query<RefRW<LobbyPlayer>, RefRW<LobbyPlayerLoadout>>())
            {
                if (lobbyPlayer.ValueRO.OwnerNetworkId != networkId)
                    continue;

                loadout.ValueRW.BasicAttackId = selectedAttackId;
                lobbyPlayer.ValueRW.Ready = false;
                break;
            }

            ecb.DestroyEntity(rpcEntity);
        }
    }
}