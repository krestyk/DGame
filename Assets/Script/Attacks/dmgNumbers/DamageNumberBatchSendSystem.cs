using Unity.Collections;
using Unity.Entities;
using Unity.NetCode;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(ServerGameplayFixedGroup))]
[UpdateAfter(typeof(DamageSystem))]
public partial struct DamageNumberBatchSendSystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<BeginSimulationEntityCommandBufferSystem.Singleton>();

        EntityQuery query = new EntityQueryBuilder(Allocator.Temp)
            .WithAll<DamageNumberEvent>()
            .Build(ref state);

        state.RequireForUpdate(query);
    }

    public void OnUpdate(ref SystemState state)
    {
        EntityCommandBuffer ecb = SystemAPI
            .GetSingleton<BeginSimulationEntityCommandBufferSystem.Singleton>()
            .CreateCommandBuffer(state.WorldUnmanaged);

        DamageNumberBatchRpc batch = new DamageNumberBatchRpc
        {
            Numbers = default
        };

        foreach (var (damageNumber, eventEntity) in SystemAPI
                     .Query<RefRO<DamageNumberEvent>>()
                     .WithEntityAccess())
        {
            if (batch.Numbers.Length >= batch.Numbers.Capacity)
            {
                foreach (var (_, connectionEntity) in SystemAPI
                             .Query<RefRO<NetworkStreamInGame>>()
                             .WithEntityAccess())
                {
                    Entity rpcEntity = ecb.CreateEntity();

                    ecb.AddComponent(rpcEntity, batch);

                    ecb.AddComponent(rpcEntity, new SendRpcCommandRequest
                    {
                        TargetConnection = connectionEntity
                    });
                }

                batch = new DamageNumberBatchRpc
                {
                    Numbers = default
                };
            }

            batch.Numbers.Add(new DamageNumberData
            {
                Damage = damageNumber.ValueRO.Damage,
                Position = damageNumber.ValueRO.Position,
                IsCritical = damageNumber.ValueRO.IsCritical ? (byte)1 : (byte)0
            });

            ecb.DestroyEntity(eventEntity);
        }

        if (batch.Numbers.Length > 0)
        {
            foreach (var (_, connectionEntity) in SystemAPI
                         .Query<RefRO<NetworkStreamInGame>>()
                         .WithEntityAccess())
            {
                Entity rpcEntity = ecb.CreateEntity();

                ecb.AddComponent(rpcEntity, batch);

                ecb.AddComponent(rpcEntity, new SendRpcCommandRequest
                {
                    TargetConnection = connectionEntity
                });
            }
        }
    }
}