using System;
using Unity.Entities;
using Unity.Mathematics;

[Serializable]
public class CritBonusEffectData : ShopItemEffectData
{
    public float Chance;
    public float Multiplier;

    public override void Apply(EntityManager entityManager, Entity playerEntity)
    {
        if (!entityManager.HasComponent<CritBonus>(playerEntity))
        {
            entityManager.AddComponentData(playerEntity, new CritBonus
            {
                Chance = Chance,
                Multiplier = Multiplier
            });

            return;
        }

        CritBonus bonus = entityManager.GetComponentData<CritBonus>(playerEntity);

        bonus.Chance += Chance;
        bonus.Multiplier += Multiplier;

        bonus.Chance = math.min(bonus.Chance, 1f);

        entityManager.SetComponentData(playerEntity, bonus);
    }
}