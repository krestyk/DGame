using UnityEngine;

[CreateAssetMenu(menuName = "Game/Attacks/Periodic Area")]
public class PeriodicAreaDefinitionAsset : ScriptableObject
{
    [Header("Identity")]
    public int AreaId;
    public string DisplayName;

    [Header("Area")]
    public float DamagePerTick = 5f;
    public float Radius = 2.5f;
    public float TickInterval = 0.5f;
    public float Lifetime = 5f;
}