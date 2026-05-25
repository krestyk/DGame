using Unity.Burst;
using Unity.Entities;
using UnityEngine;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(LobbyFlowGroup))]
public partial struct LobbyReadinessSystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<BeginSimulationEntityCommandBufferSystem.Singleton>();
        state.RequireForUpdate<MatchState>();
        state.RequireForUpdate<LobbyCountdownState>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        var matchStateEntity = SystemAPI.GetSingletonEntity<MatchState>();
        var countdownEntity = SystemAPI.GetSingletonEntity<LobbyCountdownState>();

        var matchState = SystemAPI.GetComponentRW<MatchState>(matchStateEntity);
        var countdown = SystemAPI.GetComponentRW<LobbyCountdownState>(countdownEntity);

        int playerCount = 0;
        bool allReady = true;

        foreach(var player in SystemAPI.Query<RefRO<LobbyPlayer>>())
        {
            playerCount++;

            if(!player.ValueRO.Ready)
            {
                allReady = false;
                break;
            }
        }

        if(playerCount == 0) allReady = false;

        var ecb = SystemAPI.GetSingleton<BeginSimulationEntityCommandBufferSystem.Singleton>().CreateCommandBuffer(state.WorldUnmanaged);

        if(matchState.ValueRO.Phase == MatchPhase.Lobby)
        {
            countdown.ValueRW.Remaining = countdown.ValueRO.Duration;

            if(!allReady)  return;

            var requestEntity = ecb.CreateEntity();
            ecb.AddComponent(requestEntity, new RequestChangeMatchState { TargetPhase = MatchPhase.Countdown });

            return;
        }

        //countdown
        if (!allReady)
        {
            countdown.ValueRW.Remaining = countdown.ValueRO.Duration;

            var requestEntity = ecb.CreateEntity();
            ecb.AddComponent(requestEntity, new RequestChangeMatchState { TargetPhase = MatchPhase.Lobby });
            return;
        }

        countdown.ValueRW.Remaining -= SystemAPI.Time.DeltaTime;

        if(countdown.ValueRO.Remaining <= 0f)
        {
            countdown.ValueRW.Remaining = countdown.ValueRO.Duration;

            var requestEntity = ecb.CreateEntity();
            ecb.AddComponent(requestEntity, new RequestChangeMatchState { TargetPhase = MatchPhase.LoadingGameplay });
        }
    }
}