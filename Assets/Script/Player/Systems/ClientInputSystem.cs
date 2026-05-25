using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;
using Unity.Transforms;
using UnityEngine;
using UnityEngine.InputSystem;

[WorldSystemFilter(WorldSystemFilterFlags.ClientSimulation)]
[UpdateInGroup(typeof(GhostInputSystemGroup))]
public partial class ClientInputSystem : SystemBase
{
    private InputSystem_Actions _inputActions;

    protected override void OnCreate()
    {
        RequireForUpdate<NetworkStreamInGame>();
        _inputActions = new InputSystem_Actions();
    }

    protected override void OnStartRunning()
    {
        _inputActions.Player.Enable();
    }

    protected override void OnStopRunning()
    {
        _inputActions.Player.Disable();
    }

    protected override void OnDestroy()
    {
        _inputActions?.Dispose();
    }

    protected override void OnUpdate()
    {
        Vector2 value = _inputActions.Player.Move.ReadValue<Vector2>();
        float2 move = math.normalizesafe(new float2(value.x, value.y));

        bool fireHeld = _inputActions.Player.Attack.IsPressed();

        foreach (var (moveInput, transform) in SystemAPI
                     .Query<RefRW<MoveInput>, RefRO<LocalTransform>>()
                     .WithAll<GhostOwnerIsLocal>())
        {
            float3 aimWorldPosition = GetMouseWorldPosition(transform.ValueRO.Position);

            float3 direction3 = aimWorldPosition - transform.ValueRO.Position;
            float2 aim = math.normalizesafe(
                new float2(direction3.x, direction3.z),
                new float2(1f, 0f)
            );

            moveInput.ValueRW = new MoveInput
            {
                Move = move,
                Aim = aim,
                AimWorldPosition = aimWorldPosition,
                FireHeld = fireHeld ? (byte)1 : (byte)0,
                SuperPressed = 0
            };
        }
    }

    private float3 GetMouseWorldPosition(float3 playerPosition)
    {
        Camera camera = Camera.main;

        if (camera == null)
            return playerPosition + new float3(1f, 0f, 0f);

        Vector2 mouseScreen = Mouse.current.position.ReadValue();
        Ray ray = camera.ScreenPointToRay(mouseScreen);

        Plane groundPlane = new Plane(Vector3.up, new Vector3(0f, playerPosition.y, 0f));

        if (!groundPlane.Raycast(ray, out float distance))
            return playerPosition + new float3(1f, 0f, 0f);

        Vector3 mouseWorld = ray.GetPoint(distance);

        return new float3(mouseWorld.x, playerPosition.y, mouseWorld.z);
    }
}