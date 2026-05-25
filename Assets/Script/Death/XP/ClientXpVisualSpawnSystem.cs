using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;
using Unity.Physics;
using Unity.Transforms;
using UnityEngine;

[WorldSystemFilter(WorldSystemFilterFlags.ClientSimulation)]
public partial struct ClientMoneyVisualSpawnSystem : ISystem
{
    public void OnUpdate(ref SystemState state)
    {
        EntityCommandBuffer ecb = new EntityCommandBuffer(Allocator.Temp);

        bool hasRegistry = SystemAPI.TryGetSingleton<GamePrefabRegistry>(out GamePrefabRegistry registry);

        foreach (var (rpc, rpcEntity) in SystemAPI
                     .Query<RefRO<SpawnMoneyVisualBatchRpc>>()
                     .WithAll<ReceiveRpcCommandRequest>()
                     .WithEntityAccess())
        {
            if (!hasRegistry)
            {
                Debug.LogError("[Client] SpawnMoneyVisualBatchRpc received, but GamePrefabRegistry not found.");
                ecb.DestroyEntity(rpcEntity);
                continue;
            }

            Entity prefab = registry.XpVisualPrefab;

            if (prefab == Entity.Null)
            {
                Debug.LogError("[Client] MoneyVisualPrefab is Entity.Null.");
                ecb.DestroyEntity(rpcEntity);
                continue;
            }

            LocalTransform prefabTransform = SystemAPI.GetComponent<LocalTransform>(prefab);

            for (int i = 0; i < rpc.ValueRO.Drops.Length; i++)
            {
                MoneyVisualSpawnData drop = rpc.ValueRO.Drops[i];

                Entity visualEntity = ecb.Instantiate(prefab);

                ecb.SetComponent(visualEntity, new LocalTransform
                {
                    Position = drop.Position,
                    Rotation = prefabTransform.Rotation,
                    Scale = prefabTransform.Scale
                });

                ecb.SetComponent(visualEntity, new MoneyVisual
                {
                    MoneyId = drop.MoneyId,
                    Amount = drop.Amount
                });

                Unity.Mathematics.Random random =
                    new Unity.Mathematics.Random(math.max(1u, drop.Seed));

                float2 direction = random.NextFloat2Direction();

                float3 velocity = new float3(
                    direction.x * 3f,
                    5f,
                    direction.y * 3f
                );

                ecb.SetComponent(visualEntity, new PhysicsVelocity
                {
                    Linear = velocity,
                    Angular = float3.zero
                });

                ecb.AddComponent(visualEntity, new MoneyVisualMagnet
                {
                    MagnetRadius = 5f,
                    CollectRadius = 0.5f,
                    MagnetSpeed = 15f,

                    DelayTimer = 0.5f,
                });
            }

            ecb.DestroyEntity(rpcEntity);
        }

        ecb.Playback(state.EntityManager);
        ecb.Dispose();
    }
}