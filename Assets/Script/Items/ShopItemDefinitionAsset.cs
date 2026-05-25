using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Shop/Item")]
public class ShopItemDefinitionAsset : ScriptableObject
{
    [Header("Identity")]
    public int ItemId;
    public string DisplayName;

    [TextArea]
    public string Description;

    public Sprite Icon;

    [Header("Shop")]
    public int Price = 10;

    [Header("Effects")]
    [SerializeReference]
    public List<ShopItemEffectData> Effects = new();
}