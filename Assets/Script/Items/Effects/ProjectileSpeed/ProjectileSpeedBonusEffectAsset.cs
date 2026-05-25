using System;
using Unity.Entities;

[Serializable]
public class ProjectileSpeedBonusEffectData : ShopItemEffectData
{
    public float Flat;
    public float Percent;

    public override void Apply(EntityManager entityManager, Entity playerEntity)
    {
        if (!entityManager.HasComponent<LifetimeBonus>(playerEntity))
        {
            entityManager.AddComponentData(playerEntity, new LifetimeBonus
            {
                Flat = Flat,
                Percent = Percent
            });

            return;
        }

        LifetimeBonus bonus = entityManager.GetComponentData<LifetimeBonus>(playerEntity);

        bonus.Flat += Flat;
        bonus.Percent += Percent;

        entityManager.SetComponentData(playerEntity, bonus);
    }
}