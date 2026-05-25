using Unity.Collections;
using Unity.Entities;
using Unity.NetCode;

[WorldSystemFilter(WorldSystemFilterFlags.ClientSimulation)]
public partial struct ClientMoneyCollectBatchSystem : ISystem
{
    public void OnUpdate(ref SystemState state)
    {
        EntityCommandBuffer ecb = new EntityCommandBuffer(Allocator.Temp);

        FixedList512Bytes<int> moneyIds = default;

        foreach (var (request, requestEntity) in SystemAPI
                     .Query<RefRO<CollectMoneyRequest>>()
                     .WithEntityAccess())
        {
            if (moneyIds.Length < moneyIds.Capacity)
                moneyIds.Add(request.ValueRO.MoneyId);

            ecb.DestroyEntity(requestEntity);
        }

        if (moneyIds.Length == 0)
        {
            ecb.Playback(state.EntityManager);
            ecb.Dispose();
            return;
        }

        bool hasConnection = false;
        Entity connectionEntity = Entity.Null;

        foreach (var (_, entity) in SystemAPI
                     .Query<RefRO<NetworkId>>()
                     .WithAll<NetworkStreamInGame>()
                     .WithEntityAccess())
        {
            connectionEntity = entity;
            hasConnection = true;
            break;
        }

        if (hasConnection)
        {
            Entity rpcEntity = ecb.CreateEntity();

            ecb.AddComponent(rpcEntity, new CollectMoneyBatchRpc
            {
                MoneyIds = moneyIds
            });

            ecb.AddComponent(rpcEntity, new SendRpcCommandRequest
            {
                TargetConnection = connectionEntity
            });
        }

        ecb.Playback(state.EntityManager);
        ecb.Dispose();
    }
}