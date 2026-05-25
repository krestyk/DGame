using UnityEngine;

[CreateAssetMenu(menuName = "Game/Shop/Shop Database")]
public class ShopDatabaseAsset : ScriptableObject
{
    public ShopItemDefinitionAsset[] Items;
}