using TMPro;
using Unity.NetCode;
using UnityEngine;
using UnityEngine.UI;

public class LobbyReadyButtonMono : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private TMP_Text buttonText;

    private bool _canReady;

    private void Awake()
    {
        button.onClick.AddListener(OnClicked);
        button.interactable = false;

        if (buttonText != null)
            buttonText.text = "Ready";
    }

    private void OnDestroy()
    {
        button.onClick.RemoveListener(OnClicked);
    }

    private void Update()
    {
        UpdateInteractable();
    }

    private void OnClicked()
    {
        if (!_canReady)
            return;

        LobbyClientContextMono context = LobbyClientContextMono.Instance;

        if (context == null)
            return;

        context.TrySendToggleReadyRpc();
    }

    public void SetReadyState(bool isReady)
    {
        if (buttonText != null)
            buttonText.text = isReady ? "Not Ready" : "Ready";
    }

    public void SetCanReady(bool canReady)
    {
        _canReady = canReady;
        UpdateInteractable();
    }

    private void UpdateInteractable()
    {
        if (button == null)
            return;

        LobbyClientContextMono context = LobbyClientContextMono.Instance;

        button.interactable =
            context != null &&
            context.IsReady &&
            _canReady;
    }
}

public struct ToggleReadyRpc : IRpcCommand
{
}