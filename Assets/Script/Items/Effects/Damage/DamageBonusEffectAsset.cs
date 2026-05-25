using System;
using Unity.Entities;

[Serializable]
public class DamageBonusEffectData : ShopItemEffectData
{
    public float Flat;
    public float Percent;

    public override void Apply(EntityManager entityManager, Entity playerEntity)
    {
        if (!entityManager.HasComponent<DamageBonus>(playerEntity))
        {
            entityManager.AddComponentData(playerEntity, new DamageBonus
            {
                Flat = Flat,
                Percent = Percent
            });

            return;
        }

        DamageBonus bonus = entityManager.GetComponentData<DamageBonus>(playerEntity);

        bonus.Flat += Flat;
        bonus.Percent += Percent;

        entityManager.SetComponentData(playerEntity, bonus);
    }
}