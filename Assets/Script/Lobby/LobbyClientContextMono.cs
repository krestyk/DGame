using Unity.Collections;
using Unity.Entities;
using Unity.NetCode;
using UnityEngine;

public class LobbyClientContextMono : MonoBehaviour
{
    public static LobbyClientContextMono Instance { get; private set; }

    public bool IsReady => _initialized && _hasConnection;

    public EntityManager EntityManager => _entityManager;
    public Entity ConnectionEntity => _connectionEntity;
    public int LocalNetworkId => _localNetworkId;

    private World _clientWorld;
    private EntityManager _entityManager;
    private Entity _connectionEntity;

    private bool _initialized;
    private bool _hasConnection;
    private int _localNetworkId = -1;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private void Update()
    {
        TryInitializeClientWorld();

        if (_initialized)
        {
            if (!IsCachedConnectionValid())
            {
                _hasConnection = false;
                _connectionEntity = Entity.Null;
                _localNetworkId = -1;
            }

            if (!_hasConnection)
                TryFindConnection();
        }
    }

    public bool TrySendToggleReadyRpc()
    {
        if (!IsReady)
            return false;

        if (!IsCachedConnectionValid())
            return false;

        Entity rpcEntity = _entityManager.CreateEntity();

        _entityManager.AddComponentData(rpcEntity, new ToggleReadyRpc());

        _entityManager.AddComponentData(rpcEntity, new SendRpcCommandRequest
        {
            TargetConnection = _connectionEntity
        });

        return true;
    }

    public bool TrySendSelectCharacterRpc(int characterId)
    {
        Debug.Log("[Lobby] Character selection is disabled.");
        return false;
    }

    public bool TrySendSelectBasicAttackRpc(int basicAttackId)
    {
        Debug.Log("[Lobby] Basic attack selection is disabled.");
        return false;
    }

    public void ClearCachedState()
    {
        _clientWorld = null;
        _entityManager = default;
        _connectionEntity = Entity.Null;

        _initialized = false;
        _hasConnection = false;
        _localNetworkId = -1;
    }

    private bool TryInitializeClientWorld()
    {
        if (_initialized &&
            _clientWorld != null &&
            _clientWorld.IsCreated)
        {
            return true;
        }

        _clientWorld = null;
        _entityManager = default;
        _connectionEntity = Entity.Null;

        _initialized = false;
        _hasConnection = false;
        _localNetworkId = -1;

        if (!ClientServerBootstrap.HasClientWorlds)
            return false;

        World world = ClientServerBootstrap.ClientWorld;

        if (world == null || !world.IsCreated)
        {
            if (ClientServerBootstrap.ClientWorlds.Count == 0)
                return false;

            world = ClientServerBootstrap.ClientWorlds[0];

            if (world == null || !world.IsCreated)
                return false;
        }

        _clientWorld = world;
        _entityManager = world.EntityManager;
        _initialized = true;

        return true;
    }

    private void TryFindConnection()
    {
        if (_entityManager == default)
            return;

        EntityQuery query = _entityManager.CreateEntityQuery(
            ComponentType.ReadOnly<NetworkId>(),
            ComponentType.ReadOnly<NetworkStreamConnection>(),
            ComponentType.ReadOnly<NetworkStreamInGame>());

        if (query.IsEmptyIgnoreFilter)
        {
            query.Dispose();
            return;
        }

        using NativeArray<Entity> entities = query.ToEntityArray(Allocator.Temp);

        for (int i = 0; i < entities.Length; i++)
        {
            Entity entity = entities[i];

            if (!_entityManager.Exists(entity))
                continue;

            if (!_entityManager.HasComponent<NetworkStreamConnection>(entity))
                continue;

            if (!_entityManager.HasBuffer<OutgoingRpcDataStreamBuffer>(entity))
                continue;

            _connectionEntity = entity;
            _localNetworkId = _entityManager.GetComponentData<NetworkId>(_connectionEntity).Value;
            _hasConnection = true;

            query.Dispose();
            return;
        }

        query.Dispose();
    }

    private bool IsCachedConnectionValid()
    {
        if (!_initialized)
            return false;

        if (_clientWorld == null || !_clientWorld.IsCreated)
            return false;

        if (_connectionEntity == Entity.Null)
            return false;

        if (!_entityManager.Exists(_connectionEntity))
            return false;

        if (!_entityManager.HasComponent<NetworkStreamConnection>(_connectionEntity))
            return false;

        if (!_entityManager.HasComponent<NetworkStreamInGame>(_connectionEntity))
            return false;

        if (!_entityManager.HasBuffer<OutgoingRpcDataStreamBuffer>(_connectionEntity))
            return false;

        return true;
    }
}