using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;
using Unity.Physics;
using Unity.Transforms;

[WorldSystemFilter(WorldSystemFilterFlags.ClientSimulation)]
public partial struct ClientMoneyVisualMagnetSystem : ISystem
{
    public void OnUpdate(ref SystemState state)
    {
        float deltaTime = SystemAPI.Time.DeltaTime;

        int localNetworkId = -1;

        foreach (RefRO<NetworkId> id in SystemAPI
                     .Query<RefRO<NetworkId>>()
                     .WithAll<NetworkStreamInGame>())
        {
            localNetworkId = id.ValueRO.Value;
            break;
        }

        if (localNetworkId < 0)
            return;

        NativeList<PlayerMagnetTarget> players =
            new NativeList<PlayerMagnetTarget>(Allocator.Temp);

        foreach (var (transform, ghostOwner, entity) in SystemAPI
                     .Query<RefRO<LocalTransform>, RefRO<GhostOwner>>()
                     .WithAll<EquippedBasicAttack>()
                     .WithNone<LobbyPlayer>()
                     .WithEntityAccess())
        {
            players.Add(new PlayerMagnetTarget
            {
                Entity = entity,
                Position = transform.ValueRO.Position,
                IsLocal = ghostOwner.ValueRO.NetworkId == localNetworkId
            });
        }

        if (players.Length == 0)
        {
            players.Dispose();
            return;
        }

        EntityCommandBuffer ecb = new EntityCommandBuffer(Allocator.Temp);

        foreach (var (visual, magnet, transform, velocity, entity) in SystemAPI
                     .Query<RefRO<MoneyVisual>, RefRW<MoneyVisualMagnet>, RefRO<LocalTransform>, RefRW<PhysicsVelocity>>()
                     .WithEntityAccess())
        {
            if (magnet.ValueRO.DelayTimer > 0f)
            {
                magnet.ValueRW.DelayTimer -= deltaTime;
                continue;
            }

            float3 moneyPosition = transform.ValueRO.Position;

            bool hasTarget = false;
            bool targetIsLocal = false;

            float3 targetPosition = float3.zero;
            float closestDistanceSq = float.MaxValue;

            for (int i = 0; i < players.Length; i++)
            {
                float distanceSq = math.distancesq(moneyPosition, players[i].Position);

                if (distanceSq >= closestDistanceSq)
                    continue;

                closestDistanceSq = distanceSq;
                targetPosition = players[i].Position;
                targetIsLocal = players[i].IsLocal;
                hasTarget = true;
            }

            if (!hasTarget)
                continue;

            float distance = math.sqrt(closestDistanceSq);

            if (distance <= magnet.ValueRO.CollectRadius)
            {
                if (targetIsLocal)
                {
                    Entity requestEntity = ecb.CreateEntity();

                    ecb.AddComponent(requestEntity, new CollectMoneyRequest
                    {
                        MoneyId = visual.ValueRO.MoneyId
                    });
                }

                ecb.DestroyEntity(entity);
                continue;
            }

            if (distance > magnet.ValueRO.MagnetRadius)
                continue;

            float3 direction = math.normalizesafe(targetPosition - moneyPosition);

            velocity.ValueRW.Linear = direction * magnet.ValueRO.MagnetSpeed;
            velocity.ValueRW.Angular = float3.zero;
        }

        ecb.Playback(state.EntityManager);
        ecb.Dispose();

        players.Dispose();
    }

    private struct PlayerMagnetTarget
    {
        public Entity Entity;
        public float3 Position;
        public bool IsLocal;
    }
}