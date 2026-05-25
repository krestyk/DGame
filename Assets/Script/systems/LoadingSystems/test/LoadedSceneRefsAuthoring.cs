using Unity.Entities;
using Unity.NetCode;

public struct LoadedSceneRefs : IComponentData
{
    public Entity LobbySceneEntity;
    public Entity GameplaySceneEntity;

    public bool GameplayLoadRequested;
    public bool LobbyUnloadRequested;

    public bool LoadGameplayRpcSent;
    public bool GameplayLoadedRpcSent;

    public int LobbyUnloadDelayTicks;
}

public struct LoadGameplaySceneRpc : IRpcCommand
{
}

public struct GameplaySceneLoadedRpc : IRpcCommand
{
}

public struct UnloadLobbySceneRpc : IRpcCommand
{
}

public struct GameplaySceneReady : IComponentData
{
}