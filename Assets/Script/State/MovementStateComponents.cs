using Unity.Entities;

public enum MovementStateType : byte
{
    Idle = 0,
    Moving = 1,
    Chasing = 2,
    Wandering = 3,
    Stationary = 4
}

public struct MovementState : IComponentData
{
    public MovementStateType Value;
}