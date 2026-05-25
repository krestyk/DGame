using System;
using Unity.Entities;

[Serializable]
public abstract class ShopItemEffectData
{
    public abstract void Apply(EntityManager entityManager, Entity playerEntity);
}