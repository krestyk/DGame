using Unity.Collections;
using Unity.Entities;
using Unity.NetCode;
using UnityEngine;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(LoadingFlowGroup))]
public partial struct GameplaySceneLoadedRpcReceiveSystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<BeginSimulationEntityCommandBufferSystem.Singleton>();

        var query = new EntityQueryBuilder(Allocator.Temp)
            .WithAll<GameplaySceneLoadedRpc, ReceiveRpcCommandRequest>()
            .Build(ref state);

        state.RequireForUpdate(query);
    }

    public void OnUpdate(ref SystemState state)
    {
        var ecb = SystemAPI
            .GetSingleton<BeginSimulationEntityCommandBufferSystem.Singleton>()
            .CreateCommandBuffer(state.WorldUnmanaged);

        foreach (var (request, rpcEntity) in SystemAPI
                     .Query<RefRO<ReceiveRpcCommandRequest>>()
                     .WithAll<GameplaySceneLoadedRpc>()
                     .WithEntityAccess())
        {
            Entity connection = request.ValueRO.SourceConnection;

            int networkId = -1;

            if (SystemAPI.HasComponent<NetworkId>(connection))
                networkId = SystemAPI.GetComponent<NetworkId>(connection).Value;

            bool alreadyReady = SystemAPI.HasComponent<GameplaySceneReady>(connection);

            if (!alreadyReady)
            {
                ecb.AddComponent<GameplaySceneReady>(connection);

                Debug.Log("[ServerReady] klient gotov, nid=" + networkId);
            }
            else
            {
                Debug.Log("[ServerReady] povtorniy ready rpc, nid=" + networkId);
            }

            ecb.DestroyEntity(rpcEntity);
        }
    }
}