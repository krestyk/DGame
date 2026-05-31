using Unity.Collections;
using Unity.Entities;
using Unity.NetCode;
using UnityEngine;

public class PlayerHealthBarBinderMono : MonoBehaviour
{
    [SerializeField] private HealthBar healthBar;

    private World _clientWorld;
    private EntityManager _entityManager;
    private Entity _localPlayerEntity = Entity.Null;

    private void Awake()
    {
        if (healthBar == null)
            healthBar = GetComponent<HealthBar>();
    }

    private void Update()
    {
        if (healthBar == null)
            return;

        if (!TryFindClientWorld())
            return;

        if (!TryFindLocalPlayer())
            return;

        if (!_entityManager.Exists(_localPlayerEntity))
        {
            _localPlayerEntity = Entity.Null;
            return;
        }

        if (!_entityManager.HasComponent<Health>(_localPlayerEntity))
            return;

        Health health = _entityManager.GetComponentData<Health>(_localPlayerEntity);

        healthBar.SetHealth(health.Value, health.MaxValue);
    }

    private bool TryFindClientWorld()
    {
        if (_clientWorld != null && _clientWorld.IsCreated)
            return true;

        _clientWorld = ClientServerBootstrap.ClientWorld;

        if (_clientWorld == null || !_clientWorld.IsCreated)
            return false;

        _entityManager = _clientWorld.EntityManager;
        return true;
    }

    private bool TryFindLocalPlayer()
    {
        if (_localPlayerEntity != Entity.Null && _entityManager.Exists(_localPlayerEntity))
            return true;

        EntityQuery query = _entityManager.CreateEntityQuery(
            ComponentType.ReadOnly<GhostOwnerIsLocal>(),
            ComponentType.ReadOnly<Health>()
        );

        using NativeArray<Entity> entities = query.ToEntityArray(Allocator.Temp);

        if (entities.Length == 0)
            return false;

        _localPlayerEntity = entities[0];
        return true;
    }
}