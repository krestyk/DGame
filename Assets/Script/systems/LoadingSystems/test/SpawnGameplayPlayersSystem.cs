using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;
using Unity.Scenes;
using Unity.Transforms;
using UnityEngine;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(LoadingFlowGroup))]
[UpdateAfter(typeof(LoadingGameplayServerSceneSystem))]
public partial struct SpawnGameplayPlayersSystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<BeginSimulationEntityCommandBufferSystem.Singleton>();
        state.RequireForUpdate<MatchState>();
        state.RequireForUpdate<MatchTravelState>();
        state.RequireForUpdate<MatchTravelConfig>();
        state.RequireForUpdate<LoadedSceneRefs>();
        state.RequireForUpdate<GamePrefabRegistry>();
    }

    public void OnUpdate(ref SystemState state)
    {
        var matchEntity = SystemAPI.GetSingletonEntity<MatchState>();
        var matchState = state.EntityManager.GetComponentData<MatchState>(matchEntity);

        if (matchState.Phase != MatchPhase.LoadingGameplay)
            return;

        var travelEntity = SystemAPI.GetSingletonEntity<MatchTravelState>();
        var travelState = state.EntityManager.GetComponentData<MatchTravelState>(travelEntity);

        var refsEntity = SystemAPI.GetSingletonEntity<LoadedSceneRefs>();
        var refsData = state.EntityManager.GetComponentData<LoadedSceneRefs>(refsEntity);

        var ecb = SystemAPI.GetSingleton<BeginSimulationEntityCommandBufferSystem.Singleton>()
            .CreateCommandBuffer(state.WorldUnmanaged);

        // ÑEÑÉÑ|Ñy ÑyÑsÑÇÑÄÑ{Ñy ÑÖÑwÑu ÑxÑpÑÉÑÅÑpÑrÑ~ÑuÑ~Ñç, ÑwÑtÑvÑ} Ñ~ÑuÑ}Ñ~ÑÄÑsÑÄ,
        // ÑÅÑÄÑÑÑÄÑ} ÑÇÑpÑxÑÇÑuÑäÑpÑuÑ} Ñ{Ñ|ÑyÑuÑ~ÑÑÑpÑ} ÑrÑçÑsÑÇÑÖÑxÑyÑÑÑé lobby.
        if (travelState.PlayersSpawned)
        {
            if (!refsData.LobbyUnloadRequested)
            {
                if (refsData.LobbyUnloadDelayTicks > 0)
                {
                    refsData.LobbyUnloadDelayTicks--;
                    state.EntityManager.SetComponentData(refsEntity, refsData);
                    return;
                }

                foreach (var (_, connectionEntity) in SystemAPI
                             .Query<RefRO<NetworkId>>()
                             .WithAll<NetworkStreamInGame, GameplaySceneReady>()
                             .WithEntityAccess())
                {
                    var rpc = ecb.CreateEntity();

                    ecb.AddComponent<UnloadLobbySceneRpc>(rpc);

                    ecb.AddComponent(rpc, new SendRpcCommandRequest
                    {
                        TargetConnection = connectionEntity
                    });
                }

                if (refsData.LobbySceneEntity != Entity.Null)
                {
                    SceneSystem.UnloadScene(state.WorldUnmanaged, refsData.LobbySceneEntity);
                    Debug.Log("[Server] Lobby subscene unload requested");
                }

                refsData.LobbyUnloadRequested = true;
                state.EntityManager.SetComponentData(refsEntity, refsData);

                var changeStateEntity = ecb.CreateEntity();
                ecb.AddComponent(changeStateEntity, new RequestChangeMatchState
                {
                    TargetPhase = MatchPhase.InGame
                });

                Debug.Log("[Server] UnloadLobbySceneRpc sent. Match changing to InGame");
            }

            return;
        }

        if (refsData.GameplaySceneEntity == Entity.Null)
            return;

        if (!SceneSystem.IsSceneLoaded(state.WorldUnmanaged, refsData.GameplaySceneEntity))
            return;

        // ÑGÑtÑvÑ}, ÑÅÑÄÑ{Ñp ÑrÑÉÑu Ñ{Ñ|ÑyÑuÑ~ÑÑÑç ÑÅÑÄÑtÑÑÑrÑuÑÇÑtÑëÑÑ ÑxÑpÑsÑÇÑÖÑxÑ{ÑÖ gameplay scene.
        bool allClientsReady = true;
        int clientCount = 0;

        foreach (var (_, connectionEntity) in SystemAPI
                     .Query<RefRO<NetworkId>>()
                     .WithAll<NetworkStreamInGame>()
                     .WithEntityAccess())
        {
            clientCount++;

            if (!SystemAPI.HasComponent<GameplaySceneReady>(connectionEntity))
            {
                allClientsReady = false;
                break;
            }
        }

        if (clientCount == 0 || !allClientsReady)
        {
            Debug.Log("[Server] Waiting for clients to load gameplay scene...");
            return;
        }

        var prefabs = SystemAPI.GetSingleton<GamePrefabRegistry>();

        int spawnIndex = 0;
        int spawnedCount = 0;

        foreach (var (lobbyPlayer, loadout, owner, entity) in SystemAPI
                     .Query<RefRO<LobbyPlayer>, RefRO<LobbyPlayerLoadout>, RefRO<OwnedByPlayer>>()
                     .WithEntityAccess())
        {
            var gameplayEntity = ecb.Instantiate(prefabs.GameplayPlayerPrefab);

            ecb.SetComponent(gameplayEntity, new GhostOwner
            {
                NetworkId = owner.ValueRO.NetworkId
            });

            ecb.AddComponent(gameplayEntity, new OwnedByPlayer
            {
                NetworkId = owner.ValueRO.NetworkId
            });

            ecb.AddComponent<DestroyWithOwner>(gameplayEntity);

            ecb.SetComponent(gameplayEntity, new CharacterSelection
            {
                CharacterId = lobbyPlayer.ValueRO.CharacterId
            });

            ecb.SetComponent(gameplayEntity, new EquippedBasicAttack
            {
                AttackId = loadout.ValueRO.BasicAttackId
            });

            ecb.AddComponent(gameplayEntity, new BasicAttackCooldown
            {
                Timer = 0f,
            });

            float3 spawnPosition = new float3(spawnIndex * 2f, 1f, 0f);
            ecb.SetComponent(gameplayEntity, LocalTransform.FromPosition(spawnPosition));

            // ÑBÑpÑwÑ~ÑÄ: ÑÖÑtÑpÑ|ÑëÑuÑ} ÑÉÑÑÑpÑÇÑçÑz LobbyPlayer ghost Ñ~Ñp ÑÉÑuÑÇÑrÑuÑÇÑu.
            // ÑKÑ|ÑyÑuÑ~ÑÑ ÑtÑÄÑ|ÑwÑuÑ~ ÑÅÑÄÑ|ÑÖÑâÑyÑÑÑé despawn ÑâÑuÑÇÑuÑx NetCode.
            ecb.DestroyEntity(entity);

            spawnIndex++;
            spawnedCount++;
        }

        if (spawnedCount == 0)
            return;

        travelState.PlayersSpawned = true;
        state.EntityManager.SetComponentData(travelEntity, travelState);

        // ÑDÑpÑvÑ} NetCode Ñ~ÑuÑÉÑ{ÑÄÑ|ÑéÑ{ÑÄ ÑÑÑyÑ{ÑÄÑr, ÑâÑÑÑÄÑqÑç Ñ{Ñ|ÑyÑuÑ~ÑÑ ÑÅÑÄÑ|ÑÖÑâÑyÑ| despawn LobbyPlayer.
        refsData.LobbyUnloadDelayTicks = 5;
        state.EntityManager.SetComponentData(refsEntity, refsData);

        Debug.Log($"[Server] Gameplay players spawned: {spawnedCount}");
    }
}