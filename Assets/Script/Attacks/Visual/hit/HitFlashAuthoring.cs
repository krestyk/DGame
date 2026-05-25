using Unity.Entities;
using Unity.NetCode;
using UnityEngine;

[GhostComponent]
public struct HitReactCounter : IComponentData
{
    [GhostField] public int Value;
}

public struct HitFlashVisualLink : IComponentData
{
    public Entity OverlayEntity;
}

public struct HitFlashRuntime : IComponentData
{
    public float TimeLeft;
    public float Duration;
}

public struct HitReactClientState : IComponentData
{
    public int LastSeenCounter;
}

public class HitFlashAuthoring : MonoBehaviour
{
    public GameObject HitFlashOverlay;
    public float Duration = 0.08f;

    private class Baker : Baker<HitFlashAuthoring>
    {
        public override void Bake(HitFlashAuthoring authoring)
        {
            Entity root = GetEntity(TransformUsageFlags.Dynamic);
            Entity overlay = GetEntity(authoring.HitFlashOverlay, TransformUsageFlags.Dynamic);

            AddComponent(root, new HitReactCounter { Value = 0 });
            AddComponent(root, new HitFlashVisualLink { OverlayEntity = overlay });
            AddComponent(root, new HitFlashRuntime { TimeLeft = 0f, Duration = authoring.Duration });
            AddComponent(root, new HitReactClientState { LastSeenCounter = 0 });
        }
    }
}