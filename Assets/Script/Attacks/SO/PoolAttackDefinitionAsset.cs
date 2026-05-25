using Unity.Entities;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Attacks/Pool Attack")]
public class PoolAttackDefinitionAsset : AttackDefinitionAsset
{
    public override AttackType Type => AttackType.Pool;

    [Header("Throw")]
    public float Range = 6f;
    public float BottleFlightSpeed = 8f;
    public float ArcHeight = 2.5f;

    [Header("Area To Spawn")]
    public PeriodicAreaDefinitionAsset AreaDefinition;

    public override void BakeAttack(
        DynamicBuffer<AttackDefinitionHeaderElement> headers,
        DynamicBuffer<ProjectileAttackElement> projectiles,
        DynamicBuffer<PoolAttackElement> pools)
    {
        BakeHeader(headers);

        pools.Add(new PoolAttackElement
        {
            AttackId = AttackId,

            Range = Range,
            BottleFlightSpeed = BottleFlightSpeed,
            ArcHeight = ArcHeight,

            AreaId = AreaDefinition != null ? AreaDefinition.AreaId : -1
        });
    }
}