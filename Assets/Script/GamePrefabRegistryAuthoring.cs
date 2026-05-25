using Unity.Entities;
using UnityEngine;

public struct GamePrefabRegistry : IComponentData
{
    public Entity LobbyPlayerPrefab;
    public Entity GameplayPlayerPrefab;
    public Entity EnemyPrefab;

    public Entity XpVisualPrefab;

    public Entity ServerProjectilePrefab;
    public Entity VisualProjectilePrefab;

    public Entity EnemySpawnTelegraphPrefab;
    public float EnemySpawnTelegraphDelay;

    public Entity PuddlePrefab;
}

public class GamePrefabRegistryAuthoring : MonoBehaviour    
{
    [Header("Network Ghost Prefabs")]
    public GameObject LobbyPlayerPrefab;
    public GameObject GameplayPlayerPrefab;
    public GameObject EnemyPrefab;

    public GameObject XpVisualPrefab;

    [Header("Enemy Spawn Telegraph")]
    public GameObject EnemySpawnTelegraphPrefab;
    public float EnemySpawnTelegraphDelay = 0.5f;   

    [Header("Server Gameplay Prefabs")]
    public GameObject ServerProjectilePrefab;

    [Header("Client Visual Prefabs")]
    public GameObject VisualProjectilePrefab;

    [Header("Client Visual Luza")]
    public GameObject PuddlePrefab;
}

public class GamePrefabRegistryBaker : Baker<GamePrefabRegistryAuthoring>
{
    public override void Bake(GamePrefabRegistryAuthoring authoring)
    {
        Entity entity = GetEntity(TransformUsageFlags.None);

        AddComponent(entity, new GamePrefabRegistry
        {
            LobbyPlayerPrefab = GetEntity(authoring.LobbyPlayerPrefab, TransformUsageFlags.Dynamic),
            GameplayPlayerPrefab = GetEntity(authoring.GameplayPlayerPrefab, TransformUsageFlags.Dynamic),
            EnemyPrefab = GetEntity(authoring.EnemyPrefab, TransformUsageFlags.Dynamic),

            XpVisualPrefab = GetEntity(authoring.XpVisualPrefab, TransformUsageFlags.Dynamic),

            ServerProjectilePrefab = GetEntity(authoring.ServerProjectilePrefab, TransformUsageFlags.Dynamic),
            VisualProjectilePrefab = GetEntity(authoring.VisualProjectilePrefab, TransformUsageFlags.Dynamic),

            PuddlePrefab = GetEntity(authoring.PuddlePrefab, TransformUsageFlags.Dynamic),

            EnemySpawnTelegraphPrefab = GetEntity(authoring.EnemySpawnTelegraphPrefab, TransformUsageFlags.Dynamic),
            EnemySpawnTelegraphDelay = authoring.EnemySpawnTelegraphDelay
        });
    }
}