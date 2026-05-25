using Unity.Burst;
using Unity.Entities;
using Unity.NetCode;
using UnityEngine;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateAfter(typeof(NetworkReceiveSystemGroup))]
public partial struct ServerJoinApprovalSystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<BeginSimulationEntityCommandBufferSystem.Singleton>();
        state.RequireForUpdate<NetworkStreamDriver>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        EntityCommandBuffer ecb = SystemAPI
            .GetSingleton<BeginSimulationEntityCommandBufferSystem.Singleton>()
            .CreateCommandBuffer(state.WorldUnmanaged);

        bool hasMatchState = SystemAPI.TryGetSingleton(out MatchState matchState);

        foreach (var (request, rpcEntity) in SystemAPI
                     .Query<RefRO<ReceiveRpcCommandRequest>>()
                     .WithAll<JoinApprovalRpc>()
                     .WithEntityAccess())
        {
            Entity connection = request.ValueRO.SourceConnection;

            if (!SystemAPI.HasComponent<NetworkStreamConnection>(connection))
            {
                ecb.DestroyEntity(rpcEntity);
                continue;
            }

            if (!hasMatchState)
            {
                continue;
            }

            if (matchState.Phase != MatchPhase.Lobby)
            {
                if (!SystemAPI.HasComponent<NetworkStreamRequestDisconnect>(connection))
                    ecb.AddComponent<NetworkStreamRequestDisconnect>(connection);

                ecb.DestroyEntity(rpcEntity);
                continue;
            }

            if (!SystemAPI.HasComponent<ConnectionApproved>(connection))
                ecb.AddComponent<ConnectionApproved>(connection);

            ecb.DestroyEntity(rpcEntity);
        }
    }
}