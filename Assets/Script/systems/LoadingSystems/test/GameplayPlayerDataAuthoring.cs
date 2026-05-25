using Unity.Entities;
using UnityEngine;

public struct CharacterSelection : IComponentData
{
    public int CharacterId;
}

public struct EquippedBasicAttack : IComponentData
{
    public int AttackId;
}

public class GameplayPlayerDataAuthoring : MonoBehaviour
{
    private class Baker : Baker<GameplayPlayerDataAuthoring>
    {
        public override void Bake(GameplayPlayerDataAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);

            AddComponent(entity, new CharacterSelection
            {
                CharacterId = -1
            });

            AddComponent(entity, new EquippedBasicAttack
            {
                AttackId = 0
            });

            AddComponent(entity, new PlayerWallet
            {
                Money = 0
            });

            AddComponent(entity, new SeparationBody
            {
                Radius = 0.6f,
                Strength = 4f,
            });

            AddComponent(entity, new Health
            {
                Value = 10,
                MaxValue = 10,
            });

            AddBuffer<OwnedShopItemElement>(entity);
        }
    }
}