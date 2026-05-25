using Unity.Entities;
using UnityEngine;

public class DropMoneyOnDeathAuthoring : MonoBehaviour
{
    public int coinCount = 4;
    public int moneyPerCoin = 10;

    private class Baker : Baker<DropMoneyOnDeathAuthoring>
    {
        public override void Bake(DropMoneyOnDeathAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);

            AddComponent(entity, new DropMoneyOnDeath
            {
                CoinCount = authoring.coinCount,
                MoneyPerCoin = authoring.moneyPerCoin
            });
        }
    }
}