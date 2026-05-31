using System.Collections.Generic;
using System.Threading;
using Unity.Entities;
using UnityEngine;

public class SessionResetControllerMono : MonoBehaviour
{
    public static SessionResetControllerMono Instance { get; private set; }

    [Header("Enable ")]
    [SerializeField] private GameObject[] enableOnReset;

    [Header("Disable ")]
    [SerializeField] private GameObject[] disableOnReset;

    private SynchronizationContext _unityContext;
    private bool _isResetting;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        _unityContext = SynchronizationContext.Current;
    }

    public void ResetToMainMenu(string reason)
    {
        if (_isResetting)
            return;

        _isResetting = true;


        SetUiToMainMenu();
        DisposeNetCodeWorlds();

        _isResetting = false;
    }

    public void RequestResetFromEcs(string reason)
    {
        if (_unityContext == null)
        {
            ResetToMainMenu(reason);
            return;
        }

        _unityContext.Post(_ =>
        {
            ResetToMainMenu(reason);
        }, null);
    }

    private void SetUiToMainMenu()
    {
        foreach (GameObject obj in disableOnReset)
        {
            if (obj != null)
                obj.SetActive(false);
        }

        foreach (GameObject obj in enableOnReset)
        {
            if (obj != null)
                obj.SetActive(true);
        }
    }

    private void DisposeNetCodeWorlds()
    {
        List<World> worldsToDispose = new List<World>();

        foreach (World world in World.All)
        {
            if (world == null || !world.IsCreated)
                continue;

            bool isClient = world.Flags.HasFlag(WorldFlags.GameClient);
            bool isServer = world.Flags.HasFlag(WorldFlags.GameServer);

            if (isClient || isServer)
                worldsToDispose.Add(world);
        }

        foreach (World world in worldsToDispose)
        {
            if (world == null || !world.IsCreated)
                continue;

            world.Dispose();
        }
    }
}