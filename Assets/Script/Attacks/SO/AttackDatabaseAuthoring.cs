using Unity.Entities;
using UnityEngine;

public class AttackDatabaseAuthoring : MonoBehaviour
{
    public AttackDefinitionAsset[] Attacks;
    public PeriodicAreaDefinitionAsset[] PeriodicAreas;

    private class Baker : Baker<AttackDatabaseAuthoring>
    {
        public override void Bake(AttackDatabaseAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.None);

            DynamicBuffer<AttackDefinitionHeaderElement> headers =
                AddBuffer<AttackDefinitionHeaderElement>(entity);

            DynamicBuffer<ProjectileAttackElement> projectiles =
                AddBuffer<ProjectileAttackElement>(entity);

            DynamicBuffer<PoolAttackElement> pools =
                AddBuffer<PoolAttackElement>(entity);

            DynamicBuffer<PeriodicAreaElement> periodicAreas =
                AddBuffer<PeriodicAreaElement>(entity);

            if (authoring.Attacks != null)
            {
                for (int i = 0; i < authoring.Attacks.Length; i++)
                {
                    AttackDefinitionAsset attack = authoring.Attacks[i];

                    if (attack == null)
                        continue;

                    attack.BakeAttack(headers, projectiles, pools);
                }
            }

            if (authoring.PeriodicAreas != null)
            {
                for (int i = 0; i < authoring.PeriodicAreas.Length; i++)
                {
                    PeriodicAreaDefinitionAsset area = authoring.PeriodicAreas[i];

                    if (area == null)
                        continue;

                    periodicAreas.Add(new PeriodicAreaElement
                    {
                        AreaId = area.AreaId,
                        DamagePerTick = area.DamagePerTick,
                        Radius = area.Radius,
                        TickInterval = area.TickInterval,
                        Lifetime = area.Lifetime
                    });
                }
            }
        }
    }
}

public struct AttackDefinitionHeaderElement : IBufferElementData
{
    public int AttackId;
    public AttackType Type;
    public float Cooldown;
}

public struct ProjectileAttackElement : IBufferElementData
{
    public int AttackId;

    public float Damage;
    public float Range;
    public float ProjectileSpeed;
    public float ProjectileLifetime;
}

public struct PoolAttackElement : IBufferElementData
{
    public int AttackId;

    public float Range;
    public float BottleFlightSpeed;
    public float ArcHeight;

    public int AreaId;
}

public struct PeriodicAreaElement : IBufferElementData
{
    public int AreaId;

    public float DamagePerTick;
    public float Radius;
    public float TickInterval;
    public float Lifetime;
}