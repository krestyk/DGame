using Unity.Collections;
using Unity.Entities;
using Unity.NetCode;

public struct LobbyPlayerLoadout : IComponentData
{
    [GhostField] public int BasicAttackId;
}