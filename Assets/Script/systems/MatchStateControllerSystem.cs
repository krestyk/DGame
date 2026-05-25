using Unity.Entities;
using Unity.NetCode;
using UnityEngine;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(SimulationSystemGroup))]
public partial struct MatchStateControllerSystem : ISystem
{
    private bool _initialized;

    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<BeginSimulationEntityCommandBufferSystem.Singleton>();
        state.RequireForUpdate<MatchState>();
    }

    public void OnUpdate(ref SystemState state)
    {
        var ecb = SystemAPI
            .GetSingleton<BeginSimulationEntityCommandBufferSystem.Singleton>()
            .CreateCommandBuffer(state.WorldUnmanaged);

        var matchState = SystemAPI.GetSingletonRW<MatchState>();

        if (!_initialized)
        {
            ApplyGroups(ref state, matchState.ValueRO.Phase);
            _initialized = true;
        }

        MatchPhase? targetPhase = null;

        foreach (var (request, entity) in
                 SystemAPI.Query<RefRO<RequestChangeMatchState>>()
                     .WithEntityAccess())
        {
            targetPhase = request.ValueRO.TargetPhase;
            ecb.DestroyEntity(entity);
        }

        if (!targetPhase.HasValue || targetPhase.Value == matchState.ValueRO.Phase)
            return;

        MatchPhase newPhase = targetPhase.Value;

        matchState.ValueRW.Phase = newPhase;

        ApplyGroups(ref state, newPhase);

        SendMatchPhaseToAllClients(ref state, ecb, newPhase);

        Debug.Log($"System state : {matchState.ValueRO.Phase}");
    }

    private void SendMatchPhaseToAllClients(
        ref SystemState state,
        EntityCommandBuffer ecb,
        MatchPhase phase)
    {
        foreach (var (_, connectionEntity) in SystemAPI
                     .Query<RefRO<NetworkStreamConnection>>()
                     .WithEntityAccess())
        {
            Entity rpcEntity = ecb.CreateEntity();

            ecb.AddComponent(rpcEntity, new MatchPhaseChangedRpc
            {
                Phase = phase
            });

            ecb.AddComponent(rpcEntity, new SendRpcCommandRequest
            {
                TargetConnection = connectionEntity
            });
        }

        Debug.Log($"[Server] MatchPhaseChangedRpc sent: {phase}");
    }

    private void ApplyGroups(ref SystemState state, MatchPhase phase)
    {
        var loadingGroup = state.World.GetExistingSystemManaged<LoadingFlowGroup>();
        var lobbyGroup = state.World.GetExistingSystemManaged<LobbyFlowGroup>();
        var matchGroup = state.World.GetExistingSystemManaged<MatchFlowGroup>();
        var serverGameplayFixedGroup = state.World.GetExistingSystemManaged<ServerGameplayFixedGroup>();

        switch (phase)
        {
            case MatchPhase.Lobby:
            case MatchPhase.Countdown:
                if (lobbyGroup != null) lobbyGroup.Enabled = true;
                if (matchGroup != null) matchGroup.Enabled = false;
                if (loadingGroup != null) loadingGroup.Enabled = false;
                if (serverGameplayFixedGroup != null) serverGameplayFixedGroup.Enabled = false;
                break;

            case MatchPhase.LoadingGameplay:
                if (loadingGroup != null) loadingGroup.Enabled = true;
                if (matchGroup != null) matchGroup.Enabled = false;
                if (lobbyGroup != null) lobbyGroup.Enabled = false;
                if (serverGameplayFixedGroup != null) serverGameplayFixedGroup.Enabled = false;
                break;

            case MatchPhase.InGame:
                if (matchGroup != null) matchGroup.Enabled = true;
                if (lobbyGroup != null) lobbyGroup.Enabled = false;
                if (loadingGroup != null) loadingGroup.Enabled = false;
                if (serverGameplayFixedGroup != null) serverGameplayFixedGroup.Enabled = true;
                break;
        }
    }
}