using Unity.Entities;

public struct PendingDamageEvent : IComponentData
{
    public Entity Source;
    public Entity Target;

    public float Damage;

    public float CritChance;
    public float CritMultiplier;

    public bool IsCritical;
}