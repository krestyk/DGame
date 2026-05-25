using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(ServerGameplayFixedGroup))]
[UpdateAfter(typeof(DeathDetectSystem))]
[UpdateBefore(typeof(DeathCleanupSystem))]
public partial struct MoneyDropOnDeathSystem : ISystem
{
    private ComponentLookup<DropMoneyOnDeath> _dropMoneyLookup;

    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<BeginSimulationEntityCommandBufferSystem.Singleton>();
        state.RequireForUpdate<DeathEvent>();

        _dropMoneyLookup = state.GetComponentLookup<DropMoneyOnDeath>(true);

        Entity counterEntity = state.EntityManager.CreateEntity();

        state.EntityManager.AddComponentData(counterEntity, new MoneyDropIdCounter
        {
            NextId = 1
        });
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        _dropMoneyLookup.Update(ref state);

        EntityCommandBuffer ecb = SystemAPI
            .GetSingleton<BeginSimulationEntityCommandBufferSystem.Singleton>()
            .CreateCommandBuffer(state.WorldUnmanaged);

        RefRW<MoneyDropIdCounter> counter = SystemAPI.GetSingletonRW<MoneyDropIdCounter>();

        NativeList<MoneyVisualSpawnData> visualDrops =
            new NativeList<MoneyVisualSpawnData>(Allocator.Temp);

        foreach (RefRO<DeathEvent> deathEvent in SystemAPI.Query<RefRO<DeathEvent>>())
        {
            Entity deadEntity = deathEvent.ValueRO.deadEntity;

            if (deadEntity == Entity.Null)
                continue;

            if (!_dropMoneyLookup.HasComponent(deadEntity))
                continue;

            DropMoneyOnDeath dropData = _dropMoneyLookup[deadEntity];

            int coinCount = math.max(1, dropData.CoinCount);

            float minutes = (float)(SystemAPI.Time.ElapsedTime / 60.0);
            float moneyTimeMultiplier = 1f + minutes * 0.12f;

            int baseMoneyPerCoin = math.max(1, dropData.MoneyPerCoin);
            int moneyPerCoin = math.max(1, (int)math.round(baseMoneyPerCoin * moneyTimeMultiplier));

            for (int i = 0; i < coinCount; i++)
            {
                int moneyId = counter.ValueRW.NextId;
                counter.ValueRW.NextId++;

                Entity moneyEntity = ecb.CreateEntity();

                ecb.AddComponent(moneyEntity, new MoneyDrop
                {
                    MoneyId = moneyId,
                    Amount = moneyPerCoin
                });

                visualDrops.Add(new MoneyVisualSpawnData
                {
                    MoneyId = moneyId,
                    Amount = moneyPerCoin,
                    Position = deathEvent.ValueRO.position,
                    Seed = (uint)(moneyId * 73856093)
                });
            }
        }

        if (visualDrops.Length > 0)
        {
            SendSpawnVisualRpcToClients(ref state, ref ecb, visualDrops);
        }

        visualDrops.Dispose();
    }

    private void SendSpawnVisualRpcToClients(
        ref SystemState state,
        ref EntityCommandBuffer ecb,
        NativeList<MoneyVisualSpawnData> visualDrops)
    {
        foreach (var (_, connectionEntity) in SystemAPI
                     .Query<RefRO<NetworkId>>()
                     .WithAll<NetworkStreamInGame>()
                     .WithEntityAccess())
        {
            SpawnMoneyVisualBatchRpc batch = new SpawnMoneyVisualBatchRpc
            {
                Drops = default
            };

            for (int i = 0; i < visualDrops.Length; i++)
            {
                if (batch.Drops.Length >= batch.Drops.Capacity)
                {
                    SendBatch(ref ecb, connectionEntity, batch);

                    batch = new SpawnMoneyVisualBatchRpc
                    {
                        Drops = default
                    };
                }

                batch.Drops.Add(visualDrops[i]);
            }

            if (batch.Drops.Length > 0)
            {
                SendBatch(ref ecb, connectionEntity, batch);
            }
        }
    }

    private void SendBatch(
        ref EntityCommandBuffer ecb,
        Entity connectionEntity,
        SpawnMoneyVisualBatchRpc batch)
    {
        Entity rpcEntity = ecb.CreateEntity();

        ecb.AddComponent(rpcEntity, batch);

        ecb.AddComponent(rpcEntity, new SendRpcCommandRequest
        {
            TargetConnection = connectionEntity
        });
    }
}