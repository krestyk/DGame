using UnityEngine;

public class ShopDatabaseRuntimeMono : MonoBehaviour
{
    public static ShopDatabaseAsset Database { get; private set; }

    [SerializeField] private ShopDatabaseAsset shopDatabase;

    private void Awake()
    {
        Database = shopDatabase;
    }

    private void OnDestroy()
    {
        if (Database == shopDatabase)
            Database = null;
    }
}