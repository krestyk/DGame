using Unity.Entities;
using Unity.NetCode;
using Unity.Scenes;
using UnityEngine;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(LoadingFlowGroup))]
public partial struct LoadingGameplayServerSceneSystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<BeginSimulationEntityCommandBufferSystem.Singleton>();
        state.RequireForUpdate<MatchState>();
        state.RequireForUpdate<MatchTravelConfig>();
        state.RequireForUpdate<LoadedSceneRefs>();
    }

    public void OnUpdate(ref SystemState state)
    {
        var matchState = SystemAPI.GetSingleton<MatchState>();

        if (matchState.Phase != MatchPhase.LoadingGameplay)
            return;

        var config = SystemAPI.GetSingleton<MatchTravelConfig>();

        var refsEntity = SystemAPI.GetSingletonEntity<LoadedSceneRefs>();
        var refsData = state.EntityManager.GetComponentData<LoadedSceneRefs>(refsEntity);

        // Server nachinaet zagruzku gameplay scene.
        if (!refsData.GameplayLoadRequested)
        {
            refsData.GameplaySceneEntity =
                SceneSystem.LoadSceneAsync(state.WorldUnmanaged, config.GameplayScene);

            refsData.GameplayLoadRequested = true;
            state.EntityManager.SetComponentData(refsEntity, refsData);

            Debug.Log("[ServerLoad] zapros zagruzki gameplay scene");
            return;
        }

        if (refsData.GameplaySceneEntity == Entity.Null)
            return;

        if (!SceneSystem.IsSceneLoaded(state.WorldUnmanaged, refsData.GameplaySceneEntity))
            return;

        // Server zagruzil gameplay scene i otpravlyaet RPC klientam.
        if (!refsData.LoadGameplayRpcSent)
        {
            var ecb = SystemAPI
                .GetSingleton<BeginSimulationEntityCommandBufferSystem.Singleton>()
                .CreateCommandBuffer(state.WorldUnmanaged);

            int sentCount = 0;

            foreach (var (_, connectionEntity) in SystemAPI
                         .Query<RefRO<NetworkId>>()
                         .WithAll<NetworkStreamInGame>()
                         .WithEntityAccess())
            {
                var rpc = ecb.CreateEntity();

                ecb.AddComponent<LoadGameplaySceneRpc>(rpc);

                ecb.AddComponent(rpc, new SendRpcCommandRequest
                {
                    TargetConnection = connectionEntity
                });

                sentCount++;
            }

            refsData.LoadGameplayRpcSent = true;
            state.EntityManager.SetComponentData(refsEntity, refsData);

            Debug.Log("[ServerLoad] gameplay scene zagruzhena");
            Debug.Log("[ServerLoad] rpc klientam otpravleno: " + sentCount);
        }
    }
}