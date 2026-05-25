using System;
using Unity.Entities;

[Serializable]
public class RadiusBonusEffectData : ShopItemEffectData
{
    public float Flat;
    public float Percent;

    public override void Apply(EntityManager entityManager, Entity playerEntity)
    {
        if (!entityManager.HasComponent<RadiusBonus>(playerEntity))
        {
            entityManager.AddComponentData(playerEntity, new RadiusBonus
            {
                Flat = Flat,
                Percent = Percent
            });

            return;
        }

        RadiusBonus bonus = entityManager.GetComponentData<RadiusBonus>(playerEntity);

        bonus.Flat += Flat;
        bonus.Percent += Percent;

        entityManager.SetComponentData(playerEntity, bonus);
    }
}