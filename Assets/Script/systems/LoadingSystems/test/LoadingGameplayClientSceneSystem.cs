using Unity.Collections;
using Unity.Entities;
using Unity.NetCode;
using Unity.Scenes;
using UnityEngine;

[WorldSystemFilter(WorldSystemFilterFlags.ClientSimulation)]
public partial struct LoadingGameplayClientSceneSystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<BeginSimulationEntityCommandBufferSystem.Singleton>();
        state.RequireForUpdate<MatchTravelConfig>();
        state.RequireForUpdate<LoadedSceneRefs>();
    }

    public void OnUpdate(ref SystemState state)
    {
        var ecb = SystemAPI.GetSingleton<BeginSimulationEntityCommandBufferSystem.Singleton>()
            .CreateCommandBuffer(state.WorldUnmanaged);

        var config = SystemAPI.GetSingleton<MatchTravelConfig>();

        var refsEntity = SystemAPI.GetSingletonEntity<LoadedSceneRefs>();
        var refsData = state.EntityManager.GetComponentData<LoadedSceneRefs>(refsEntity);

        bool shouldUnloadLobby = false;

        foreach (var (_, rpcEntity) in SystemAPI
                 .Query<RefRO<ReceiveRpcCommandRequest>>()
                 .WithAll<UnloadLobbySceneRpc>()
                 .WithEntityAccess())
        {
            shouldUnloadLobby = true;
            ecb.DestroyEntity(rpcEntity);
        }

        if (shouldUnloadLobby &&
            !refsData.LobbyUnloadRequested &&
            refsData.LobbySceneEntity != Entity.Null)
        {
            refsData.LobbyUnloadRequested = true;
            state.EntityManager.SetComponentData(refsEntity, refsData);

            SceneSystem.UnloadScene(state.WorldUnmanaged, refsData.LobbySceneEntity);

            Debug.Log("[Client] Lobby subscene unload requested by server");

            return;
        }

        bool receivedLoadGameplayRpc = false;

        // 2. „P„€„|„…„‰„y„|„y „{„€„}„p„~„t„… „x„p„s„‚„…„x„y„„„ gameplay.
        foreach (var (_, rpcEntity) in SystemAPI
                     .Query<RefRO<ReceiveRpcCommandRequest>>()
                     .WithAll<LoadGameplaySceneRpc>()
                     .WithEntityAccess())
        {
            receivedLoadGameplayRpc = true;
            ecb.DestroyEntity(rpcEntity);

            Debug.Log("[Client] LoadGameplaySceneRpc received");
        }

        if (!receivedLoadGameplayRpc && !refsData.GameplayLoadRequested)
            return;

        // 3. „H„p„„…„ƒ„{„p„u„} „x„p„s„‚„…„x„{„… gameplay subscene „~„p „{„|„y„u„~„„„u.
        if (!refsData.GameplayLoadRequested)
        {
            refsData.GameplaySceneEntity =
                SceneSystem.LoadSceneAsync(state.WorldUnmanaged, config.GameplayScene);

            refsData.GameplayLoadRequested = true;
            state.EntityManager.SetComponentData(refsEntity, refsData);

            Debug.Log("[Client] Gameplay subscene load requested");
            return;
        }

        if (refsData.GameplaySceneEntity == Entity.Null)
            return;

        if (!SceneSystem.IsSceneLoaded(state.WorldUnmanaged, refsData.GameplaySceneEntity))
            return;

        // 4. Gameplay „x„p„s„‚„…„w„u„~, „€„„„„‚„p„r„|„‘„u„} „ƒ„u„‚„r„u„‚„… „„€„t„„„r„u„‚„w„t„u„~„y„u.
        if (!refsData.GameplayLoadedRpcSent)
        {
            refsData.GameplayLoadedRpcSent = true;
            state.EntityManager.SetComponentData(refsEntity, refsData);

            var rpc = ecb.CreateEntity();

            ecb.AddComponent<GameplaySceneLoadedRpc>(rpc);
            ecb.AddComponent<SendRpcCommandRequest>(rpc);

            Debug.Log("[Client] GameplaySceneLoadedRpc sent");

            return;
        }
    }
}