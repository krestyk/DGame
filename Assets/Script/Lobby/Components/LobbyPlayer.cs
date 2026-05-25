using Unity.Entities;
using Unity.NetCode;

public struct LobbyPlayer : IComponentData
{
    [GhostField] public int OwnerNetworkId;
    [GhostField] public bool Ready;
    [GhostField] public int CharacterId;
}