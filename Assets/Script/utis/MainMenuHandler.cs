using System;
using TMPro;
using Unity.Entities;
using Unity.Entities.Serialization;
using Unity.NetCode;
using Unity.Networking.Transport;
using Unity.Networking.Transport.Relay;
using Unity.Scenes;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;
using System.Threading.Tasks;

public class MainMenuHandler : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TMP_InputField joinCodeInput;

    [Header("SubScenes")]
    [SerializeField] private EntitySceneReference bootstrapSubScene;
    [SerializeField] private EntitySceneReference lobbySubScene;

    public string joinCode;

    private Entity LoadSubScene(World world, EntitySceneReference sceneRef)
    {
        return SceneSystem.LoadSceneAsync(world.Unmanaged, sceneRef);
    }

    private void CreateLoadedSceneRefs(World world, Entity lobbySceneEntity)
    {
        var em = world.EntityManager;

        var entity = em.CreateEntity();
        em.AddComponentData(entity, new LoadedSceneRefs
        {
            LobbySceneEntity = lobbySceneEntity,
            GameplaySceneEntity = Entity.Null,
            GameplayLoadRequested = false,
            LobbyUnloadRequested = false
        });

        Debug.Log($"[{world.Name}] LoadedSceneRefs created. LobbySceneEntity = {lobbySceneEntity}");
    }

    private void LoadInitialSubScenes(World world)
    {
        LoadSubScene(world, bootstrapSubScene);
        var lobbySceneEntity = LoadSubScene(world, lobbySubScene);
        CreateLoadedSceneRefs(world, lobbySceneEntity);
    }
    private void EnableConnectionApproval(World world)
    {
        var query = world.EntityManager.CreateEntityQuery(typeof(NetworkStreamDriver));

        if (query.IsEmptyIgnoreFilter)
        {
            Debug.LogWarning($"[{world.Name}] NetworkStreamDriver not found for approval.");
            query.Dispose();
            return;
        }

        var driver = query.GetSingletonRW<NetworkStreamDriver>();
        driver.ValueRW.RequireConnectionApproval = true;

        query.Dispose();

        Debug.Log($"[{world.Name}] Connection approval enabled.");
    }

    private async void WaitForApprovalAndLoadClientSubScenes(World clientWorld)
    {
        const int maxAttempts = 100;
        const int delayMs = 100;

        for (int i = 0; i < maxAttempts; i++)
        {
            await Task.Delay(delayMs);

            if (clientWorld == null || !clientWorld.IsCreated)
                return;

            var query = clientWorld.EntityManager.CreateEntityQuery(typeof(NetworkId));
            bool approved = !query.IsEmptyIgnoreFilter;
            query.Dispose();

            if (!approved)
                continue;


            LoadInitialSubScenes(clientWorld);
            return;
        }


        SessionResetControllerMono.Instance?.ResetToMainMenu("Approval timeout");
    }
    public async void Host()
    {
        try
        {
            await UnityServices.InitializeAsync();

            if (!AuthenticationService.Instance.IsSignedIn)
                await AuthenticationService.Instance.SignInAnonymouslyAsync();

            if (ClientServerBootstrap.HasServerWorld || ClientServerBootstrap.HasClientWorlds)
            {
                Debug.LogWarning("Worlds already exist. Host cancelled.");
                return;
            }

            var allocation = await RelayService.Instance.CreateAllocationAsync(4);
            joinCode = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);

            if (joinCodeInput != null)
                joinCodeInput.text = joinCode;

            var serverData = AllocationUtils.ToRelayServerData(allocation, "dtls");
            var clientData = default(RelayServerData);

            NetworkStreamReceiveSystem.DriverConstructor =
                new RelayDriverConstructor(serverData, clientData);

            var serverWorld = ClientServerBootstrap.CreateServerWorld("ServerWorld");
            var clientWorld = ClientServerBootstrap.CreateClientWorld("ClientWorld");

            if (serverWorld == null || clientWorld == null)
            {
                Debug.LogError("Failed to create server/client worlds.");
                return;
            }

            LoadInitialSubScenes(serverWorld);

            EnableConnectionApproval(serverWorld);
            EnableConnectionApproval(clientWorld);

            var serverQuery = serverWorld.EntityManager.CreateEntityQuery(typeof(NetworkStreamDriver));
            if (serverQuery.IsEmptyIgnoreFilter)
            {
                Debug.LogError("Server NetworkStreamDriver not found.");
                return;
            }

            var serverDriver = serverQuery.GetSingletonRW<NetworkStreamDriver>();
            serverDriver.ValueRW.Listen(NetworkEndpoint.AnyIpv4);

            var ipcEndpoint = serverDriver.ValueRW.DriverStore
                .GetDriverInstanceRO(1).driver.GetLocalEndpoint();

            var clientQuery = clientWorld.EntityManager.CreateEntityQuery(typeof(NetworkStreamDriver));
            if (clientQuery.IsEmptyIgnoreFilter)
            {
                Debug.LogError("Client NetworkStreamDriver not found.");
                return;
            }

            var clientDriver = clientQuery.GetSingletonRW<NetworkStreamDriver>();
            clientDriver.ValueRW.Connect(clientWorld.EntityManager, ipcEndpoint);

            WaitForApprovalAndLoadClientSubScenes(clientWorld);

            Debug.Log("Host started");
            Debug.Log("Join code: " + joinCode);
        }
        catch (RelayServiceException e)
        {
            Debug.LogWarning("Host failed: " + e.Message);
        }
        catch (Exception e)
        {
            Debug.LogError("Unexpected host error: " + e);
        }
    }

    public async void Join()
    {
        try
        {
            if (joinCodeInput == null)
            {
                Debug.LogWarning("Join input field is not assigned.");
                return;
            }

            var inputCode = joinCodeInput.text?.Trim();

            if (string.IsNullOrWhiteSpace(inputCode))
            {
                Debug.LogWarning("Join code is empty.");
                return;
            }

            joinCode = inputCode;

            await UnityServices.InitializeAsync();

            if (!AuthenticationService.Instance.IsSignedIn)
                await AuthenticationService.Instance.SignInAnonymouslyAsync();

            if (ClientServerBootstrap.HasClientWorlds)
            {
                Debug.LogWarning("Client world already exists. Join cancelled.");
                return;
            }

            JoinAllocation joinAllocation;
            try
            {
                joinAllocation = await RelayService.Instance.JoinAllocationAsync(joinCode);
            }
            catch (RelayServiceException e)
            {
                Debug.LogWarning("Join failed. Invalid or unavailable join code. " + e.Message);
                return;
            }

            var serverData = default(RelayServerData);
            var clientData = AllocationUtils.ToRelayServerData(joinAllocation, "dtls");

            NetworkStreamReceiveSystem.DriverConstructor =
                new RelayDriverConstructor(serverData, clientData);

            var clientWorld = ClientServerBootstrap.CreateClientWorld("ClientWorld");
            if (clientWorld == null)
            {
                Debug.LogError("Failed to create ClientWorld.");
                return;
            }
            EnableConnectionApproval(clientWorld);

            var request = clientWorld.EntityManager.CreateEntity(typeof(NetworkStreamRequestConnect));
            clientWorld.EntityManager.SetComponentData(request, new NetworkStreamRequestConnect
            {
                Endpoint = clientData.Endpoint
            });
            WaitForApprovalAndLoadClientSubScenes(clientWorld);
            Debug.Log("Join started");
        }
        catch (ServicesInitializationException e)
        {
            Debug.LogWarning("Services init failed: " + e.Message);
        }
        catch (AuthenticationException e)
        {
            Debug.LogWarning("Auth failed: " + e.Message);
        }
        catch (RequestFailedException e)
        {
            Debug.LogWarning("Request failed: " + e.Message);
        }
        catch (Exception e)
        {
            Debug.LogError("Unexpected join error: " + e);
        }
    }
}