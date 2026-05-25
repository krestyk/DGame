using Unity.Collections;
using Unity.Entities;
using Unity.NetCode;

public struct PendingLobbySpawn : IComponentData
{
    public Entity Connection;
}

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
public partial struct GoInGameServerSystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<BeginSimulationEntityCommandBufferSystem.Singleton>();
        state.RequireForUpdate<LobbyPlayerSpawner>();
        state.RequireForUpdate<GamePrefabRegistry>();
        state.RequireForUpdate<MatchState>();

        var rpcQuery = new EntityQueryBuilder(Allocator.Temp)
            .WithAll<GoInGameRequest, ReceiveRpcCommandRequest>()
            .Build(ref state);

        state.RequireForUpdate(rpcQuery);
    }

    public void OnUpdate(ref SystemState state)
    {
        var matchState = SystemAPI.GetSingleton<MatchState>();

        var ecb = SystemAPI
            .GetSingleton<BeginSimulationEntityCommandBufferSystem.Singleton>()
            .CreateCommandBuffer(state.WorldUnmanaged);

        foreach (var (reqSrc, reqEntity) in SystemAPI
                     .Query<RefRO<ReceiveRpcCommandRequest>>()
                     .WithAll<GoInGameRequest>()
                     .WithEntityAccess())
        {
            Entity connection = reqSrc.ValueRO.SourceConnection;


            if (matchState.Phase != MatchPhase.Lobby)
            {
                if (!SystemAPI.HasComponent<NetworkStreamRequestDisconnect>(connection))
                {
                    ecb.AddComponent<NetworkStreamRequestDisconnect>(connection);
                }

                ecb.DestroyEntity(reqEntity);
                continue;
            }

            if (!SystemAPI.HasComponent<NetworkStreamInGame>(connection))
            {
                ecb.AddComponent<NetworkStreamInGame>(connection);
            }

            if (!SystemAPI.HasComponent<ConnectionState>(connection))
            {
                ecb.AddComponent(connection, new ConnectionState());
            }

            Entity pendingEntity = ecb.CreateEntity();

            ecb.AddComponent(pendingEntity, new PendingLobbySpawn
            {
                Connection = connection
            });

            ecb.DestroyEntity(reqEntity);
        }
    }
}

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
public partial struct LobbySpawnServerSystem : ISystem
{
    private ComponentLookup<NetworkId> _networkIdLookup;

    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<BeginSimulationEntityCommandBufferSystem.Singleton>();
        state.RequireForUpdate<GamePrefabRegistry>();
        state.RequireForUpdate<MatchState>();

        _networkIdLookup = state.GetComponentLookup<NetworkId>(true);
    }

    public void OnUpdate(ref SystemState state)
    {
        var matchState = SystemAPI.GetSingleton<MatchState>();

        var ecb = SystemAPI
            .GetSingleton<BeginSimulationEntityCommandBufferSystem.Singleton>()
            .CreateCommandBuffer(state.WorldUnmanaged);

        if (matchState.Phase != MatchPhase.Lobby)
        {
            foreach (var (_, pendingEntity) in SystemAPI
                         .Query<RefRO<PendingLobbySpawn>>()
                         .WithEntityAccess())
            {
                ecb.DestroyEntity(pendingEntity);
            }

            return;
        }

        _networkIdLookup.Update(ref state);

        if (!SystemAPI.TryGetSingleton<GamePrefabRegistry>(out var prefabs))
            return;

        Entity prefab = prefabs.LobbyPlayerPrefab;

        foreach (var (pending, pendingEntity) in SystemAPI
                     .Query<RefRO<PendingLobbySpawn>>()
                     .WithEntityAccess())
        {
            Entity connection = pending.ValueRO.Connection;

            if (!SystemAPI.HasComponent<NetworkStreamInGame>(connection))
            {
                ecb.DestroyEntity(pendingEntity);
                continue;
            }

            if (!_networkIdLookup.HasComponent(connection))
            {
                ecb.DestroyEntity(pendingEntity);
                continue;
            }

            int networkId = _networkIdLookup[connection].Value;
            Entity playerEntity = ecb.Instantiate(prefab);

            ecb.SetComponent(playerEntity, new GhostOwner
            {
                NetworkId = networkId
            });

            ecb.SetComponent(playerEntity, new LobbyPlayer
            {
                OwnerNetworkId = networkId,
                Ready = false,
                CharacterId = 0
            });

            ecb.SetComponent(playerEntity, new LobbyPlayerLoadout
            {
                BasicAttackId = 0
            });

            ecb.AddComponent(playerEntity, new OwnedByPlayer
            {
                NetworkId = networkId
            });

            ecb.AddComponent<DestroyWithOwner>(playerEntity);

            ecb.DestroyEntity(pendingEntity);
        }
    }
}