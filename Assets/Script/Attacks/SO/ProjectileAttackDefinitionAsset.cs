using Unity.Entities;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Attacks/Projectile Attack")]
public class ProjectileAttackDefinitionAsset : AttackDefinitionAsset
{
    public override AttackType Type => AttackType.Projectile;

    [Header("Projectile")]
    public float Damage = 10f;
    public float Range = 20f;
    public float ProjectileSpeed = 12f;
    public float ProjectileLifetime = 2f;

    public override void BakeAttack(
        DynamicBuffer<AttackDefinitionHeaderElement> headers,
        DynamicBuffer<ProjectileAttackElement> projectiles,
        DynamicBuffer<PoolAttackElement> pools
    )
    {
        BakeHeader(headers);

        projectiles.Add(new ProjectileAttackElement
        {
            AttackId = AttackId,
            Damage = Damage,
            Range = Range,
            ProjectileSpeed = ProjectileSpeed,
            ProjectileLifetime = ProjectileLifetime
        });
    }
}