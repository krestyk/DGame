using Unity.Entities;
using UnityEngine;

public abstract class AttackDefinitionAsset : ScriptableObject
{
    [Header("Common")]
    public int AttackId;
    public string DisplayName;
    public float Cooldown = 1f;

    public abstract AttackType Type { get; }

    public abstract void BakeAttack(
        DynamicBuffer<AttackDefinitionHeaderElement> headers,
        DynamicBuffer<ProjectileAttackElement> projectiles,
        DynamicBuffer<PoolAttackElement> pools
    );

    protected void BakeHeader(DynamicBuffer<AttackDefinitionHeaderElement> headers)
    {
        headers.Add(new AttackDefinitionHeaderElement
        {
            AttackId = AttackId,
            Type = Type,
            Cooldown = Cooldown
        });
    }
}