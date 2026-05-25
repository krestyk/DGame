using System.Collections.Generic;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

public class LobbyUiControllerMono : MonoBehaviour
{
    [Header("Cards")]
    [SerializeField] private Transform cardsRoot;
    [SerializeField] private LobbyPlayerCardUI cardPrefab;

    [Header("Ready")]
    [SerializeField] private LobbyReadyButtonMono readyButton;

    private readonly Dictionary<int, LobbyPlayerCardUI> _cards = new();
    private readonly Dictionary<int, LobbyPlayerUiData> _knownPlayers = new();

    private void Update()
    {
        LobbyClientContextMono context = LobbyClientContextMono.Instance;

        if (context == null || !context.IsReady)
            return;

        RefreshLobbyPlayers(context);
    }

    private void RefreshLobbyPlayers(LobbyClientContextMono context)
    {
        EntityManager entityManager = context.EntityManager;

        EntityQuery query = entityManager.CreateEntityQuery(
            ComponentType.ReadOnly<LobbyPlayer>());

        using NativeArray<Entity> entities = query.ToEntityArray(Allocator.Temp);

        Dictionary<int, LobbyPlayerUiData> currentPlayers = new();

        foreach (Entity entity in entities)
        {
            LobbyPlayer player = entityManager.GetComponentData<LobbyPlayer>(entity);

            if (player.OwnerNetworkId < 0)
                continue;

            LobbyPlayerUiData data = new LobbyPlayerUiData
            {
                OwnerNetworkId = player.OwnerNetworkId,
                Ready = player.Ready
            };

            currentPlayers[data.OwnerNetworkId] = data;

            if (!_knownPlayers.TryGetValue(data.OwnerNetworkId, out LobbyPlayerUiData oldData))
            {
                AddPlayer(data);
            }
            else if (!oldData.Equals(data))
            {
                UpdatePlayer(data);
            }

            UpdateLocalPlayerUi(data, context.LocalNetworkId);
        }

        RemoveMissingPlayers(currentPlayers);

        _knownPlayers.Clear();

        foreach (KeyValuePair<int, LobbyPlayerUiData> pair in currentPlayers)
            _knownPlayers[pair.Key] = pair.Value;

        query.Dispose();
    }

    private void AddPlayer(LobbyPlayerUiData data)
    {
        if (_cards.ContainsKey(data.OwnerNetworkId))
            return;

        LobbyPlayerCardUI card = Instantiate(cardPrefab, cardsRoot);
        card.Bind(data);

        _cards.Add(data.OwnerNetworkId, card);
    }

    private void UpdatePlayer(LobbyPlayerUiData data)
    {
        if (_cards.TryGetValue(data.OwnerNetworkId, out LobbyPlayerCardUI card))
            card.Refresh(data);
    }

    private void RemoveMissingPlayers(Dictionary<int, LobbyPlayerUiData> currentPlayers)
    {
        foreach (KeyValuePair<int, LobbyPlayerUiData> pair in _knownPlayers)
        {
            if (!currentPlayers.ContainsKey(pair.Key))
                RemovePlayer(pair.Key);
        }
    }

    private void RemovePlayer(int ownerNetworkId)
    {
        if (!_cards.TryGetValue(ownerNetworkId, out LobbyPlayerCardUI card))
            return;

        Destroy(card.gameObject);
        _cards.Remove(ownerNetworkId);
    }

    private void UpdateLocalPlayerUi(LobbyPlayerUiData data, int localNetworkId)
    {
        bool isLocalPlayer = data.OwnerNetworkId == localNetworkId;

        if (_cards.TryGetValue(data.OwnerNetworkId, out LobbyPlayerCardUI card))
            card.SetInteractable(false);

        if (!isLocalPlayer || readyButton == null)
            return;

        readyButton.SetReadyState(data.Ready);
        readyButton.SetCanReady(true);
    }

    public void ClearCards()
    {
        foreach (KeyValuePair<int, LobbyPlayerCardUI> pair in _cards)
        {
            if (pair.Value != null)
                Destroy(pair.Value.gameObject);
        }

        _cards.Clear();
        _knownPlayers.Clear();
    }
}