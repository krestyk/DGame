using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;
using UnityEngine;

public struct MoveInput : IInputComponentData
{
    public float2 Move;
    public float2 Aim;

    public float3 AimWorldPosition;

    public byte FireHeld;
    public byte SuperPressed;
}

public struct BasicAttackCooldown : IComponentData
{
    public float Timer;
}

public class PlayerInputAuthoring : MonoBehaviour
{
}

public class MoveInputBaker : Baker<PlayerInputAuthoring>
{
    public override void Bake(PlayerInputAuthoring authoring)
    {
        Entity entity = GetEntity(TransformUsageFlags.Dynamic);
        AddComponent<MoveInput>(entity);
    }
}