using Unity.Mathematics;
using UnityEngine;

public class DamageNumberWorldController : MonoBehaviour
{
    public static DamageNumberWorldController Instance { get; private set; }

    [SerializeField] private DamageNumberWorldView prefab;
    [SerializeField] private Camera targetCamera;
    [SerializeField] private Vector3 worldOffset = new Vector3(0f, 1.4f, 0f);

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (targetCamera == null)
            targetCamera = Camera.main;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void Spawn(float damage, float3 worldPosition, bool isCritical)
    {
        if (prefab == null)
            return;

        if (targetCamera == null)
            targetCamera = Camera.main;

        Vector3 spawnPosition = (Vector3)worldPosition + worldOffset;

        DamageNumberWorldView view = Instantiate(prefab, spawnPosition, Quaternion.identity);
        view.Init(damage, isCritical, targetCamera);
    }
}