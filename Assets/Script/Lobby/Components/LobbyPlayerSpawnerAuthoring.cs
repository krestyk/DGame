using Unity.Entities;
using UnityEngine;

public struct LobbyPlayerSpawner : IComponentData
{
    public Entity LobbyPlayerPrefab;
}

public class LobbyPlayerSpawnerAuthoring : MonoBehaviour
{
    public GameObject lobbyPlayerGhostPrefab;

    private class Baker : Baker<LobbyPlayerSpawnerAuthoring>
    {
        public override void Bake(LobbyPlayerSpawnerAuthoring authoring)
        {
            var entity = GetEntity(TransformUsageFlags.None);

            AddComponent(entity, new LobbyPlayerSpawner
            {
                LobbyPlayerPrefab = GetEntity(authoring.lobbyPlayerGhostPrefab, TransformUsageFlags.Dynamic)
            });
        }
    }
}