using System.Collections.Generic;
using Unity.Collections;
using Unity.Entities;
using Unity.NetCode;
using Unity.Transforms;
using UnityEngine;

public class EnemySpawnTelegraphVisualBridge : MonoBehaviour
{
    [SerializeField] private GameObject spawnEffectPrefab;
    [SerializeField] private float yOffset = 0.02f;

    private World _clientWorld;
    private EntityManager _entityManager;
    private EntityQuery _query;

    private readonly Dictionary<Entity, GameObject> _spawnedEffects = new();

    private void Update()
    {
        if (!EnsureClientWorld())
            return;

        using NativeArray<Entity> entities = _query.ToEntityArray(Allocator.Temp);
        using NativeArray<LocalTransform> transforms = _query.ToComponentDataArray<LocalTransform>(Allocator.Temp);

        for (int i = 0; i < entities.Length; i++)
        {
            Entity entity = entities[i];

            if (_spawnedEffects.ContainsKey(entity))
                continue;

            LocalTransform localTransform = transforms[i];

            Vector3 position = localTransform.Position;
            position.y += yOffset;

            GameObject effect = Instantiate(
                spawnEffectPrefab,
                position,
                Quaternion.identity
            );

            _spawnedEffects.Add(entity, effect);
        }

        CleanupDestroyedTelegraphs();
    }

    private bool EnsureClientWorld()
    {
        if (_clientWorld != null && _clientWorld.IsCreated)
            return true;

        _clientWorld = ClientServerBootstrap.ClientWorld;

        if (_clientWorld == null || !_clientWorld.IsCreated)
            return false;

        _entityManager = _clientWorld.EntityManager;

        _query = _entityManager.CreateEntityQuery(
            ComponentType.ReadOnly<EnemySpawnTelegraph>(),
            ComponentType.ReadOnly<LocalTransform>()
        );

        return true;
    }

    private void CleanupDestroyedTelegraphs()
    {
        List<Entity> toRemove = null;

        foreach ((Entity entity, GameObject effect) in _spawnedEffects)
        {
            bool entityStillExists =
                _entityManager.Exists(entity) &&
                _entityManager.HasComponent<EnemySpawnTelegraph>(entity);
                    
            if (entityStillExists)
                continue;

            if (effect != null)
                Destroy(effect);

            toRemove ??= new List<Entity>();
            toRemove.Add(entity);
        }

        if (toRemove == null)
            return;

        for (int i = 0; i < toRemove.Count; i++)
            _spawnedEffects.Remove(toRemove[i]);
    }
}