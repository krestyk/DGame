using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.NetCode;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
public partial struct ToggleReadyServerSystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<BeginSimulationEntityCommandBufferSystem.Singleton>();

        EntityQuery rpcQuery = new EntityQueryBuilder(Allocator.Temp)
            .WithAll<ToggleReadyRpc, ReceiveRpcCommandRequest>()
            .Build(ref state);

        state.RequireForUpdate(rpcQuery);
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        EntityCommandBuffer ecb = SystemAPI
            .GetSingleton<BeginSimulationEntityCommandBufferSystem.Singleton>()
            .CreateCommandBuffer(state.WorldUnmanaged);

        foreach (var (request, rpcEntity) in SystemAPI
                     .Query<RefRO<ReceiveRpcCommandRequest>>()
                     .WithAll<ToggleReadyRpc>()
                     .WithEntityAccess())
        {
            Entity connection = request.ValueRO.SourceConnection;

            if (!SystemAPI.HasComponent<NetworkId>(connection))
            {
                ecb.DestroyEntity(rpcEntity);
                continue;
            }

            int networkId = SystemAPI.GetComponent<NetworkId>(connection).Value;

            foreach (RefRW<LobbyPlayer> player in SystemAPI.Query<RefRW<LobbyPlayer>>())
            {
                if (player.ValueRO.OwnerNetworkId != networkId)
                    continue;

                player.ValueRW.Ready = !player.ValueRO.Ready;
                break;
            }

            ecb.DestroyEntity(rpcEntity);
        }
    }
}