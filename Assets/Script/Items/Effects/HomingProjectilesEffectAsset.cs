using System;
using Unity.Entities;
using Unity.Mathematics;

[Serializable]
public class HomingProjectilesEffectData : ShopItemEffectData
{
    public float TurnSpeed = 180f;
    public float SearchRadius = 8f;

    public override void Apply(EntityManager entityManager, Entity playerEntity)
    {
        if (!entityManager.HasComponent<HomingProjectilesBonus>(playerEntity))
        {
            entityManager.AddComponentData(playerEntity, new HomingProjectilesBonus
            {
                TurnSpeed = TurnSpeed,
                SearchRadius = SearchRadius
            });

            return;
        }

        HomingProjectilesBonus bonus =
            entityManager.GetComponentData<HomingProjectilesBonus>(playerEntity);

        bonus.TurnSpeed += TurnSpeed;
        bonus.SearchRadius = math.max(bonus.SearchRadius, SearchRadius);

        entityManager.SetComponentData(playerEntity, bonus);
    }
}