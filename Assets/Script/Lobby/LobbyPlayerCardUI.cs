using System;
using UnityEngine;
using UnityEngine.UI;

public class LobbyPlayerCardUI : MonoBehaviour
{
    [Header("Ready Icons")]
    [SerializeField] private GameObject notReadyIcon;
    [SerializeField] private GameObject readyIcon;

    [Header("Selection UI To Disable")]
    [SerializeField] private GameObject selectionRoot;
    [SerializeField] private Button characterButton;
    [SerializeField] private Button basicAttackButton;
    [SerializeField] private Button[] passiveButtons = new Button[4];
    [SerializeField] private Button activeButton;

    public int OwnerNetworkId { get; private set; }

    private void Awake()
    {
        DisableSelectionUi();
    }

    public void Bind(LobbyPlayerUiData data)
    {
        OwnerNetworkId = data.OwnerNetworkId;
        Refresh(data);
    }

    public void Refresh(LobbyPlayerUiData data)
    {
        OwnerNetworkId = data.OwnerNetworkId;
        SetReadyVisual(data.Ready);
        DisableSelectionUi();
    }

    public void SetInteractable(bool interactable)
    {
        DisableSelectionUi();
    }

    private void SetReadyVisual(bool ready)
    {
        if (notReadyIcon != null)
            notReadyIcon.SetActive(!ready);

        if (readyIcon != null)
            readyIcon.SetActive(ready);
    }

    private void DisableSelectionUi()
    {
        if (selectionRoot != null)
            selectionRoot.SetActive(false);

        if (characterButton != null)
            characterButton.interactable = false;

        if (basicAttackButton != null)
            basicAttackButton.interactable = false;

        if (activeButton != null)
            activeButton.interactable = false;

        if (passiveButtons == null)
            return;

        for (int i = 0; i < passiveButtons.Length; i++)
        {
            if (passiveButtons[i] != null)
                passiveButtons[i].interactable = false;
        }
    }
}

[Serializable]
public struct LobbyPlayerUiData : IEquatable<LobbyPlayerUiData>
{
    public int OwnerNetworkId;
    public bool Ready;

    public bool Equals(LobbyPlayerUiData other)
    {
        return OwnerNetworkId == other.OwnerNetworkId &&
               Ready == other.Ready;
    }
}