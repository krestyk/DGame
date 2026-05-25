using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.NetCode;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
public partial struct DestroyDisconnectCleanupSystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<BeginSimulationEntityCommandBufferSystem.Singleton>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        var ecb = SystemAPI.GetSingleton<BeginSimulationEntityCommandBufferSystem.Singleton>()
            .CreateCommandBuffer(state.WorldUnmanaged);

        using var disconnectedNetworkIds = new NativeList<int>(Allocator.Temp);

        foreach (var (connectionState, connectionEntity) in SystemAPI
                     .Query<RefRO<ConnectionState>>()
                     .WithNone<ConnectionCleanupHandled>()
                     .WithEntityAccess())
        {
            if (connectionState.ValueRO.CurrentState != ConnectionState.State.Disconnected)
                continue;

            var networkId = connectionState.ValueRO.NetworkId;

            if (networkId > 0)
                disconnectedNetworkIds.Add(networkId);

            ecb.AddComponent<ConnectionCleanupHandled>(connectionEntity);
        }

        if (disconnectedNetworkIds.Length == 0)
            return;

        foreach (var (owner, entity) in SystemAPI
                     .Query<RefRO<OwnedByPlayer>>()
                     .WithAll<DestroyWithOwner>()
                     .WithEntityAccess())
        {
            for (int i = 0; i < disconnectedNetworkIds.Length; i++)
            {
                if (owner.ValueRO.NetworkId != disconnectedNetworkIds[i])
                    continue;

                ecb.DestroyEntity(entity);
                break;
            }
        }
    }
}