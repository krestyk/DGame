using Unity.Burst;
using Unity.Collections;
using Unity.Entities;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(ServerGameplayFixedGroup))]
public partial struct AttackRouterSystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<BeginSimulationEntityCommandBufferSystem.Singleton>();
        state.RequireForUpdate<AttackDefinitionHeaderElement>();

        EntityQuery query = new EntityQueryBuilder(Allocator.Temp)
            .WithAll<AttackRequest>()
            .Build(ref state);

        state.RequireForUpdate(query);
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        EntityCommandBuffer ecb = SystemAPI
            .GetSingleton<BeginSimulationEntityCommandBufferSystem.Singleton>()
            .CreateCommandBuffer(state.WorldUnmanaged);

        DynamicBuffer<AttackDefinitionHeaderElement> attackHeaders =
            SystemAPI.GetSingletonBuffer<AttackDefinitionHeaderElement>(true);

        foreach (var (request, requestEntity) in SystemAPI
                     .Query<RefRO<AttackRequest>>()
                     .WithEntityAccess())
        {
            Entity source = request.ValueRO.source;
            int attackId = request.ValueRO.attackId;

            if (attackId < 0)
            {
                ecb.DestroyEntity(requestEntity);
                continue;
            }

            if (!SystemAPI.HasComponent<EquippedBasicAttack>(source))
            {
                ecb.DestroyEntity(requestEntity);
                continue;
            }

            if (!TryFindAttackHeader(attackHeaders, attackId, out AttackDefinitionHeaderElement header))
            {
                ecb.DestroyEntity(requestEntity);
                continue;
            }

            // Router opredelyaet tip ataki i napravlyaet zapros v nuzhnuyu systemu
            switch (header.Type)
            {
                case AttackType.Projectile:
                    {
                        Entity projectileRequest = ecb.CreateEntity();

                        ecb.AddComponent(projectileRequest, new ProjectileAttackRequest
                        {
                            Source = source,
                            AttackId = attackId,
                            Aim = request.ValueRO.Aim
                        });

                        break;
                    }

                case AttackType.Pool:
                    {
                        Entity poolRequest = ecb.CreateEntity();

                        ecb.AddComponent(poolRequest, new PoolAttackRequest
                        {
                            Source = source,
                            AttackId = attackId,
                            Aim = request.ValueRO.Aim,
                            TargetPosition = request.ValueRO.TargetPosition
                        });

                        break;
                    }
            }

            ecb.DestroyEntity(requestEntity);
        }
    }

    private static bool TryFindAttackHeader(
        DynamicBuffer<AttackDefinitionHeaderElement> headers,
        int attackId,
        out AttackDefinitionHeaderElement result)
    {
        for (int i = 0; i < headers.Length; i++)
        {
            AttackDefinitionHeaderElement header = headers[i];

            if (header.AttackId != attackId)
                continue;

            result = header;
            return true;
        }

        result = default;
        return false;
    }
}