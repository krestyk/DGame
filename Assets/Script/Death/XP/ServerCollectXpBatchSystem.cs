using Unity.Collections;
using Unity.Entities;
using Unity.NetCode;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(ServerGameplayFixedGroup))]
public partial struct ServerCollectMoneyBatchSystem : ISystem
{
    public void OnUpdate(ref SystemState state)
    {
        EntityCommandBuffer ecb = new EntityCommandBuffer(Allocator.Temp);

        NativeParallelHashMap<int, MoneyLookupData> moneyById =
            new NativeParallelHashMap<int, MoneyLookupData>(1024, Allocator.Temp);

        foreach (var (moneyDrop, moneyEntity) in SystemAPI
                     .Query<RefRO<MoneyDrop>>()
                     .WithEntityAccess())
        {
            moneyById.TryAdd(moneyDrop.ValueRO.MoneyId, new MoneyLookupData
            {
                Entity = moneyEntity,
                Amount = moneyDrop.ValueRO.Amount
            });
        }

        NativeParallelHashSet<int> acceptedIds =
            new NativeParallelHashSet<int>(128, Allocator.Temp);

        foreach (var (rpc, rpcEntity) in SystemAPI
                     .Query<RefRO<CollectMoneyBatchRpc>>()
                     .WithAll<ReceiveRpcCommandRequest>()
                     .WithEntityAccess())
        {
            int totalMoney = 0;

            for (int i = 0; i < rpc.ValueRO.MoneyIds.Length; i++)
            {
                int moneyId = rpc.ValueRO.MoneyIds[i];

                if (acceptedIds.Contains(moneyId))
                    continue;

                if (!moneyById.TryGetValue(moneyId, out MoneyLookupData data))
                    continue;

                acceptedIds.Add(moneyId);

                totalMoney += data.Amount;
                ecb.DestroyEntity(data.Entity);
            }

            if (totalMoney > 0)
            {
                foreach (RefRW<PlayerWallet> wallet in SystemAPI.Query<RefRW<PlayerWallet>>())
                {
                    wallet.ValueRW.Money += totalMoney;
                }
            }

            ecb.DestroyEntity(rpcEntity);
        }

        acceptedIds.Dispose();
        moneyById.Dispose();

        ecb.Playback(state.EntityManager);
        ecb.Dispose();
    }

    private struct MoneyLookupData
    {
        public Entity Entity;
        public int Amount;
    }
}