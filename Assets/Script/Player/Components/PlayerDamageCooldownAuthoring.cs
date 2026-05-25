using Unity.Entities;
using UnityEngine;

public class PlayerDamageCooldownAuthoring : MonoBehaviour
{
    public float Duration = 0.5f;
}

public class PlayerDamageCooldownBaker : Baker<PlayerDamageCooldownAuthoring>
{
    public override void Bake(PlayerDamageCooldownAuthoring authoring)
    {
        Entity entity = GetEntity(TransformUsageFlags.Dynamic);

        AddComponent(entity, new PlayerDamageCooldown
        {
            TimeLeft = 0f,
            Duration = authoring.Duration
        });
    }
}

public struct PlayerDamageCooldown : IComponentData
{
    public float TimeLeft;
    public float Duration;
}