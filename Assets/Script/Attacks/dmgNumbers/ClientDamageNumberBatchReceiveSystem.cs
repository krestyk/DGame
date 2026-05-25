using Unity.Collections;
using Unity.Entities;
using Unity.NetCode;

[WorldSystemFilter(WorldSystemFilterFlags.ClientSimulation)]
public partial struct ClientDamageNumberBatchReceiveSystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        EntityQuery query = new EntityQueryBuilder(Allocator.Temp)
            .WithAll<DamageNumberBatchRpc, ReceiveRpcCommandRequest>()
            .Build(ref state);

        state.RequireForUpdate(query);
    }

    public void OnUpdate(ref SystemState state)
    {
        EntityCommandBuffer ecb = new EntityCommandBuffer(Allocator.Temp);

        DamageNumberWorldController controller = DamageNumberWorldController.Instance;

        foreach (var (rpc, rpcEntity) in SystemAPI
                     .Query<RefRO<DamageNumberBatchRpc>>()
                     .WithAll<ReceiveRpcCommandRequest>()
                     .WithEntityAccess())
        {
            if (controller != null)
            {
                for (int i = 0; i < rpc.ValueRO.Numbers.Length; i++)
                {
                    DamageNumberData number = rpc.ValueRO.Numbers[i];

                    controller.Spawn(
                        number.Damage,
                        number.Position,
                        number.IsCritical != 0
                    );
                }
            }

            ecb.DestroyEntity(rpcEntity);
        }

        ecb.Playback(state.EntityManager);
        ecb.Dispose();
    }
}