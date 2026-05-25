using Unity.Entities;
using Unity.NetCode;
using UnityEngine;

public class ClientShopContextMono : MonoBehaviour
{
    public static ClientShopContextMono Instance { get; private set; }

    private World _clientWorld;
    private EntityManager _entityManager;
    private Entity _connectionEntity;

    private bool _initialized;
    private bool _hasConnection;

    public bool IsReady => _initialized && _hasConnection;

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

        if (_initialized && !_hasConnection)
            TryFindConnection();
    }

    public bool TrySendBuyItemRpc(int itemId)
    {
        if (!IsReady)
            return false;

        Entity rpcEntity = _entityManager.CreateEntity();

        _entityManager.AddComponentData(rpcEntity, new BuyShopItemRpc
        {
            ItemId = itemId
        });

        _entityManager.AddComponentData(rpcEntity, new SendRpcCommandRequest
        {
            TargetConnection = _connectionEntity
        });

        return true;
    }

    public bool TryGetLocalMoney(out int money)
    {
        money = 0;

        if (!_initialized || _entityManager == default)
            return false;

        if (!_hasConnection)
            TryFindConnection();

        if (!_hasConnection)
            return false;

        if (!_entityManager.HasComponent<NetworkId>(_connectionEntity))
            return false;

        int localNetworkId = _entityManager.GetComponentData<NetworkId>(_connectionEntity).Value;

        EntityQuery query = _entityManager.CreateEntityQuery(
            ComponentType.ReadOnly<PlayerWallet>(),
            ComponentType.ReadOnly<GhostOwner>(),
            ComponentType.ReadOnly<EquippedBasicAttack>(),
            ComponentType.Exclude<LobbyPlayer>());

        using Unity.Collections.NativeArray<Entity> entities =
            query.ToEntityArray(Unity.Collections.Allocator.Temp);

        for (int i = 0; i < entities.Length; i++)
        {
            Entity entity = entities[i];

            GhostOwner ghostOwner = _entityManager.GetComponentData<GhostOwner>(entity);

            if (ghostOwner.NetworkId != localNetworkId)
                continue;

            money = _entityManager.GetComponentData<PlayerWallet>(entity).Money;
            return true;
        }

        return false;
    }

    private bool TryInitializeClientWorld()
    {
        if (_initialized && _clientWorld != null && _clientWorld.IsCreated)
            return true;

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
        EntityQuery query = _entityManager.CreateEntityQuery(
            ComponentType.ReadOnly<NetworkId>(),
            ComponentType.ReadOnly<NetworkStreamInGame>());

        if (query.IsEmptyIgnoreFilter)
            return;

        _connectionEntity = query.GetSingletonEntity();
        _hasConnection = true;
    }
}