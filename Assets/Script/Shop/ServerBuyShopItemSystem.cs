using Unity.Collections;
using Unity.Entities;
using Unity.NetCode;
using UnityEngine;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(SimulationSystemGroup))]
public partial class ServerBuyShopItemSystem : SystemBase
{
    private EntityQuery _rpcQuery;

    protected override void OnCreate()
    {
        RequireForUpdate<MatchState>();

        _rpcQuery = GetEntityQuery(
            ComponentType.ReadOnly<BuyShopItemRpc>(),
            ComponentType.ReadOnly<ReceiveRpcCommandRequest>());
    }

    protected override void OnUpdate()
    {
        ShopDatabaseAsset database = ShopDatabaseRuntimeMono.Database;

        NativeArray<Entity> rpcEntities = _rpcQuery.ToEntityArray(Allocator.Temp);
        NativeArray<BuyShopItemRpc> buyRpcs = _rpcQuery.ToComponentDataArray<BuyShopItemRpc>(Allocator.Temp);
        NativeArray<ReceiveRpcCommandRequest> requests = _rpcQuery.ToComponentDataArray<ReceiveRpcCommandRequest>(Allocator.Temp);

        MatchState matchState = SystemAPI.GetSingleton<MatchState>();

        ComponentLookup<NetworkId> networkIdLookup = GetComponentLookup<NetworkId>(true);

        for (int i = 0; i < rpcEntities.Length; i++)
        {
            Entity rpcEntity = rpcEntities[i];
            BuyShopItemRpc rpc = buyRpcs[i];
            ReceiveRpcCommandRequest request = requests[i];

            if (matchState.Phase != MatchPhase.InGame)
            {
                EntityManager.DestroyEntity(rpcEntity);
                continue;
            }

            if (database == null)
            {
                EntityManager.DestroyEntity(rpcEntity);
                continue;
            }

            Entity connection = request.SourceConnection;

            if (!networkIdLookup.HasComponent(connection))
            {
                EntityManager.DestroyEntity(rpcEntity);
                continue;
            }

            int buyerNetworkId = networkIdLookup[connection].Value;
            int itemId = rpc.ItemId;

            ShopItemDefinitionAsset item = FindItem(database, itemId);

            if (item == null)
            {
                EntityManager.DestroyEntity(rpcEntity);
                continue;
            }

            Entity playerEntity = FindGameplayPlayerByNetworkId(buyerNetworkId);

            if (playerEntity == Entity.Null)
            {
                EntityManager.DestroyEntity(rpcEntity);
                continue;
            }

            if (!EntityManager.HasComponent<PlayerWallet>(playerEntity))
            {
                EntityManager.DestroyEntity(rpcEntity);
                continue;
            }

            PlayerWallet wallet = EntityManager.GetComponentData<PlayerWallet>(playerEntity);

            if (wallet.Money < item.Price)
            {
                EntityManager.DestroyEntity(rpcEntity);
                continue;
            }

            SubtractMoneyFromAllPlayers(item.Price);
            AddOrStackOwnedItem(playerEntity, item.ItemId);
            ApplyItemEffects(playerEntity, item);

            EntityManager.DestroyEntity(rpcEntity);
        }

        rpcEntities.Dispose();
        buyRpcs.Dispose();
        requests.Dispose();
    }

    private static ShopItemDefinitionAsset FindItem(ShopDatabaseAsset database, int itemId)
    {
        if (database == null || database.Items == null)
            return null;

        for (int i = 0; i < database.Items.Length; i++)
        {
            ShopItemDefinitionAsset item = database.Items[i];

            if (item == null)
                continue;

            if (item.ItemId == itemId)
                return item;
        }

        return null;
    }

    private Entity FindGameplayPlayerByNetworkId(int networkId)
    {
        foreach (var (owner, entity) in SystemAPI
                     .Query<RefRO<OwnedByPlayer>>()
                     .WithAll<EquippedBasicAttack>()
                     .WithEntityAccess())
        {
            if (owner.ValueRO.NetworkId == networkId)
                return entity;
        }

        return Entity.Null;
    }

    private void SubtractMoneyFromAllPlayers(int amount)
    {
        foreach (RefRW<PlayerWallet> wallet in SystemAPI.Query<RefRW<PlayerWallet>>())
        {
            wallet.ValueRW.Money -= amount;

            if (wallet.ValueRW.Money < 0)
                wallet.ValueRW.Money = 0;
        }
    }

    private void AddOrStackOwnedItem(Entity playerEntity, int itemId)
    {
        if (!EntityManager.HasBuffer<OwnedShopItemElement>(playerEntity))
            EntityManager.AddBuffer<OwnedShopItemElement>(playerEntity);

        DynamicBuffer<OwnedShopItemElement> items =
            EntityManager.GetBuffer<OwnedShopItemElement>(playerEntity);

        for (int i = 0; i < items.Length; i++)
        {
            OwnedShopItemElement item = items[i];

            if (item.ItemId != itemId)
                continue;

            item.Stacks += 1;
            items[i] = item;
            return;
        }

        items.Add(new OwnedShopItemElement
        {
            ItemId = itemId,
            Stacks = 1
        });
    }

    private void ApplyItemEffects(Entity playerEntity, ShopItemDefinitionAsset item)
    {
        if (item.Effects == null)
            return;

        for (int i = 0; i < item.Effects.Count; i++)
        {
            ShopItemEffectData effect = item.Effects[i];

            if (effect == null)
                continue;

            effect.Apply(EntityManager, playerEntity);
        }
    }
}