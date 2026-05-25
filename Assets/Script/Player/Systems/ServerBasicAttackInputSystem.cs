using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(ServerGameplayFixedGroup))]
[UpdateBefore(typeof(AttackRouterSystem))]
public partial struct ServerBasicAttackInputSystem : ISystem
{
    private const float MinAttackCooldown = 0.05f;

    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<BeginSimulationEntityCommandBufferSystem.Singleton>();
        state.RequireForUpdate<AttackDefinitionHeaderElement>();

        EntityQuery query = new EntityQueryBuilder(Allocator.Temp)
            .WithAll<MoveInput, EquippedBasicAttack, BasicAttackCooldown>()
            .WithNone<Prefab>()
            .Build(ref state);

        state.RequireForUpdate(query);
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        float dt = SystemAPI.Time.DeltaTime;

        EntityCommandBuffer ecb = SystemAPI
            .GetSingleton<BeginSimulationEntityCommandBufferSystem.Singleton>()
            .CreateCommandBuffer(state.WorldUnmanaged);

        DynamicBuffer<AttackDefinitionHeaderElement> attackHeaders =
            SystemAPI.GetSingletonBuffer<AttackDefinitionHeaderElement>(true);

        foreach (var (input, equippedAttack, cooldown, playerEntity) in SystemAPI
                     .Query<RefRO<MoveInput>, RefRO<EquippedBasicAttack>, RefRW<BasicAttackCooldown>>()
                     .WithNone<Prefab>()
                     .WithEntityAccess())
        {
            cooldown.ValueRW.Timer -= dt;

            if (cooldown.ValueRW.Timer < 0f)
                cooldown.ValueRW.Timer = 0f;

            if (input.ValueRO.FireHeld == 0)
                continue;

            if (cooldown.ValueRO.Timer > 0f)
                continue;

            int attackId = equippedAttack.ValueRO.AttackId;

            if (attackId < 0)
                continue;

            if (!TryFindAttackHeader(attackHeaders, attackId, out AttackDefinitionHeaderElement header))
                continue;

            float2 aim = input.ValueRO.Aim;

            if (math.lengthsq(aim) < 0.001f)
                continue;

            Entity requestEntity = ecb.CreateEntity();


            // Server poluchaet input ataki i sozdaet AttackRequest
            ecb.AddComponent(requestEntity, new AttackRequest
            {
                source = playerEntity,
                attackId = attackId,
                Aim = math.normalize(aim),
                TargetPosition = input.ValueRO.AimWorldPosition
            });

            float finalCooldown = math.max(header.Cooldown, MinAttackCooldown);
            cooldown.ValueRW.Timer = finalCooldown;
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