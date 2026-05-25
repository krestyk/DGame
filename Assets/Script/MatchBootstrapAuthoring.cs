using Unity.Entities;
using Unity.Entities.Serialization;
using Unity.NetCode;
using UnityEngine;

public enum MatchPhase : byte
{
    Lobby = 0,
    Countdown = 1,
    LoadingGameplay = 2,
    InGame = 3
}

public struct MatchState : IComponentData
{
    [GhostField] public MatchPhase Phase;
    public bool GameplaySceneLoadStarted;
}

public struct LobbyCountdownState : IComponentData
{
    public float Duration;
    public float Remaining;
}

public struct MatchTravelState : IComponentData
{
    public bool Active;
    public bool SceneLoadStarted;
    public bool SceneLoadedOnServer;
    public bool PlayersSpawned;
    public MatchPhase TargetPhase;
    public Entity LoadedSceneEntity;
}

public struct MatchTravelConfig : IComponentData
{
    public EntitySceneReference LobbyScene;
    public EntitySceneReference GameplayScene;
}

public struct RequestChangeMatchState : IComponentData
{
    public MatchPhase TargetPhase;
}

public class MatchBootstrapAuthoring : MonoBehaviour
{
    public EntitySceneReference lobbyScene;
    public EntitySceneReference gameplayScene;
    public float countdownSeconds = 5f;

    private class Baker : Baker<MatchBootstrapAuthoring>
    {
        public override void Bake(MatchBootstrapAuthoring authoring)
        {
            var entity = GetEntity(TransformUsageFlags.None);

            AddComponent(entity, new MatchState
            {
                Phase = MatchPhase.Lobby,
                GameplaySceneLoadStarted = false
            });

            AddComponent(entity, new LobbyCountdownState
            {
                Duration = authoring.countdownSeconds,
                Remaining = authoring.countdownSeconds
            });

            AddComponent(entity, new MatchTravelState
            {
                Active = false,
                SceneLoadStarted = false,
                SceneLoadedOnServer = false,
                PlayersSpawned = false,
                TargetPhase = MatchPhase.Lobby,
                LoadedSceneEntity = Entity.Null
            });

            AddComponent(entity, new MatchTravelConfig
            {
                LobbyScene = authoring.lobbyScene,
                GameplayScene = authoring.gameplayScene
            });
        }
    }
}