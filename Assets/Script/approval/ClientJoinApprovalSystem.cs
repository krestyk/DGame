using Unity.Burst;
using Unity.Entities;
using Unity.NetCode;

using NetcodeConnectionState = Unity.NetCode.ConnectionState;

public struct ApprovalStarted : IComponentData
{
}

[WorldSystemFilter(WorldSystemFilterFlags.ClientSimulation)]
[UpdateAfter(typeof(NetworkReceiveSystemGroup))]
public partial struct ClientJoinApprovalSystem : ISystem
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

        foreach (var (connection, connectionEntity) in SystemAPI
                     .Query<RefRO<NetworkStreamConnection>>()
                     .WithNone<NetworkId, ApprovalStarted>()
                     .WithEntityAccess())
        {
            NetcodeConnectionState.State currentState = connection.ValueRO.CurrentState;

            if (currentState == NetcodeConnectionState.State.Connecting)
                continue;

            if (currentState != NetcodeConnectionState.State.Handshake &&
                currentState != NetcodeConnectionState.State.Approval)
                continue;

            if (!SystemAPI.HasBuffer<OutgoingRpcDataStreamBuffer>(connectionEntity))
                continue;

            Entity rpcEntity = ecb.CreateEntity();

            ecb.AddComponent<JoinApprovalRpc>(rpcEntity);

            ecb.AddComponent(rpcEntity, new SendRpcCommandRequest
            {
                TargetConnection = connectionEntity
            });

            ecb.AddComponent<ApprovalStarted>(connectionEntity);
        }
    }
}