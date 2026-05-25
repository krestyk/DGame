using Unity.Collections;
using Unity.Entities;
using Unity.NetCode;
using Unity.Transforms;
using UnityEngine;

public class LocalGhostCameraTargetBinder : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Vector3 targetOffset = Vector3.zero;

    [Header("Camera")]
    [SerializeField] private Camera targetCamera;

    [Header("Dead Zone")]
    [SerializeField] private Vector2 deadZoneMin = new Vector2(0.35f, 0.35f);
    [SerializeField] private Vector2 deadZoneMax = new Vector2(0.65f, 0.65f);

    [Header("Movement")]
    [SerializeField] private float smoothTime = 0.08f;

    private World _clientWorld;
    private EntityManager _entityManager;
    private EntityQuery _playerQuery;

    private bool _initialized;
    private bool _hasTargetPosition;

    private Vector3 _velocity;
    private Vector3 _targetPosition;

    private void LateUpdate()
    {
        if (!TryInitialize())
            return;

        if (targetCamera == null)
            targetCamera = Camera.main;

        if (targetCamera == null)
            return;

        if (_playerQuery.IsEmptyIgnoreFilter)
            return;

        using NativeArray<Entity> entities = _playerQuery.ToEntityArray(Allocator.Temp);

        if (entities.Length == 0)
            return;

        Entity playerEntity = entities[0];

        if (!_entityManager.Exists(playerEntity))
            return;

        LocalToWorld localToWorld = _entityManager.GetComponentData<LocalToWorld>(playerEntity);

        Vector3 playerPosition = (Vector3)localToWorld.Position;
        Vector3 wantedTargetPosition = playerPosition + targetOffset;

        if (!_hasTargetPosition)
        {
            _targetPosition = wantedTargetPosition;
            transform.position = _targetPosition;
            _hasTargetPosition = true;
            return;
        }

        Vector3 viewportPosition = targetCamera.WorldToViewportPoint(playerPosition);

        bool outsideDeadZone =
            viewportPosition.x < deadZoneMin.x ||
            viewportPosition.x > deadZoneMax.x ||
            viewportPosition.y < deadZoneMin.y ||
            viewportPosition.y > deadZoneMax.y;

        if (outsideDeadZone)
            _targetPosition = wantedTargetPosition;

        transform.position = Vector3.SmoothDamp(
            transform.position,
            _targetPosition,
            ref _velocity,
            smoothTime
        );
    }

    private bool TryInitialize()
    {
        if (_initialized && _clientWorld != null && _clientWorld.IsCreated)
            return true;

        if (!ClientServerBootstrap.HasClientWorlds)
            return false;

        _clientWorld = ClientServerBootstrap.ClientWorld;

        if (_clientWorld == null || !_clientWorld.IsCreated)
        {
            if (ClientServerBootstrap.ClientWorlds.Count == 0)
                return false;

            _clientWorld = ClientServerBootstrap.ClientWorlds[0];

            if (_clientWorld == null || !_clientWorld.IsCreated)
                return false;
        }

        _entityManager = _clientWorld.EntityManager;

        _playerQuery = _entityManager.CreateEntityQuery(new EntityQueryDesc
        {
            All = new ComponentType[]
            {
                ComponentType.ReadOnly<GhostOwnerIsLocal>(),
                ComponentType.ReadOnly<LocalToWorld>(),
                ComponentType.ReadOnly<CharacterSelection>()
            },
            None = new ComponentType[]
            {
                ComponentType.ReadOnly<LobbyPlayer>(),
                ComponentType.ReadOnly<Prefab>()
            }
        });

        _initialized = true;
        return true;
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        if (targetCamera == null)
            return;

        Gizmos.color = Color.yellow;

        Vector3 bottomLeft = targetCamera.ViewportToWorldPoint(
            new Vector3(deadZoneMin.x, deadZoneMin.y, Mathf.Abs(targetCamera.transform.position.y))
        );

        Vector3 bottomRight = targetCamera.ViewportToWorldPoint(
            new Vector3(deadZoneMax.x, deadZoneMin.y, Mathf.Abs(targetCamera.transform.position.y))
        );

        Vector3 topLeft = targetCamera.ViewportToWorldPoint(
            new Vector3(deadZoneMin.x, deadZoneMax.y, Mathf.Abs(targetCamera.transform.position.y))
        );

        Vector3 topRight = targetCamera.ViewportToWorldPoint(
            new Vector3(deadZoneMax.x, deadZoneMax.y, Mathf.Abs(targetCamera.transform.position.y))
        );

        Gizmos.DrawLine(bottomLeft, bottomRight);
        Gizmos.DrawLine(bottomRight, topRight);
        Gizmos.DrawLine(topRight, topLeft);
        Gizmos.DrawLine(topLeft, bottomLeft);
    }
#endif
}