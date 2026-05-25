using System;
using Unity.Entities;
using Unity.Mathematics;

[Serializable]
public class SpawnPuddleOnHitEffectData : ShopItemEffectData
{
    public float Chance = 0.25f;

    public float DamagePerTick = 5f;
    public float Radius = 2.5f;
    public float TickInterval = 0.5f;
    public float Lifetime = 5f;

    public override void Apply(EntityManager entityManager, Entity playerEntity)
    {
        if (!entityManager.HasComponent<SpawnPuddleOnHitBonus>(playerEntity))
        {
            entityManager.AddComponentData(playerEntity, new SpawnPuddleOnHitBonus
            {
                Chance = Chance,
                DamagePerTick = DamagePerTick,
                Radius = Radius,
                TickInterval = TickInterval,
                Lifetime = Lifetime
            });

            return;
        }

        SpawnPuddleOnHitBonus bonus =
            entityManager.GetComponentData<SpawnPuddleOnHitBonus>(playerEntity);

        bonus.Chance += Chance;
        bonus.DamagePerTick += DamagePerTick;
        bonus.Radius += Radius;
        bonus.Lifetime += Lifetime;

        if (TickInterval > 0f)
            bonus.TickInterval = math.min(bonus.TickInterval, TickInterval);

        entityManager.SetComponentData(playerEntity, bonus);
    }
}
public struct PuddleVisualSpawn : IComponentData
{
    public float CurrentTime;
    public float SpawnTime;
    public float TargetScale;
    public float RotationSpeed;
}