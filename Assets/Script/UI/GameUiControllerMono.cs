using Unity.Entities;
using Unity.NetCode;
using UnityEngine;

public class GameUiControllerMono : MonoBehaviour
{
    [Header("Canvases")]
    [SerializeField] private GameObject canvasMainMenu;
    [SerializeField] private GameObject canvasLoading;
    [SerializeField] private GameObject canvasGameUi;

    [Header("Main Menu Panels")]
    [SerializeField] private GameObject panelMainButtons;
    [SerializeField] private GameObject panelPlay;
    [SerializeField] private GameObject panelSettings;
    [SerializeField] private GameObject panelLobby;

    [Header("Loading")]
    [SerializeField] private GameObject loadingRoot;

    private World _clientWorld;
    private EntityManager _entityManager;
    private bool _initialized;
    private MatchPhase _lastPhase = (MatchPhase)255;

    private void Start()
    {
        ShowMainMenuButtons();

        SetActiveSafe(canvasLoading, false);
        SetActiveSafe(loadingRoot, false);
        SetActiveSafe(canvasGameUi, false);
    }

    private void Update()
    {
        if (!TryInitializeClientWorld())
            return;

        if (!TryGetMatchPhase(out var phase))
            return;

        if (phase == _lastPhase)
            return;

        _lastPhase = phase;
        ApplyPhaseUi(phase);
    }

    private bool TryInitializeClientWorld()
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
        _initialized = true;

        return true;
    }

    private bool TryGetMatchPhase(out MatchPhase phase)
    {
        phase = MatchPhase.Lobby;

        var query = _entityManager.CreateEntityQuery(ComponentType.ReadOnly<MatchState>());

        if (query.IsEmptyIgnoreFilter)
            return false;

        phase = query.GetSingleton<MatchState>().Phase;
        return true;
    }

    private void ApplyPhaseUi(MatchPhase phase)
    {
        Debug.Log($"[GameUiControllerMono] ApplyPhaseUi: {phase}");

        switch (phase)
        {
            case MatchPhase.Lobby:
            case MatchPhase.Countdown:
                ShowLobby();
                break;

            case MatchPhase.LoadingGameplay:
                ShowLoading();
                break;

            case MatchPhase.InGame:
                ShowGameUi();
                break;
        }
    }

    // ===== Buttons =====

    public void OnPlayPressed()
    {
        ShowOnlyMainPanel(panelPlay);
    }

    public void OnSettingsPressed()
    {
        ShowOnlyMainPanel(panelSettings);
    }

    public void OnBackToMainButtonsPressed()
    {
        ShowMainMenuButtons();
    }

    public void OnBackFromLobbyPressed()
    {
        // ÑPÑÄÑ{Ñp ÑÑÑÄÑ|ÑéÑ{ÑÄ ÑrÑyÑxÑÖÑpÑ|ÑéÑ~ÑçÑz ÑrÑçÑáÑÄÑt ÑyÑx Ñ|ÑÄÑqÑqÑy ÑÄÑqÑÇÑpÑÑÑ~ÑÄ Ñr Ñ}ÑuÑ~Ñê.
        // ÑPÑÄÑÑÑÄÑ} ÑÉÑêÑtÑp Ñ}ÑÄÑwÑ~ÑÄ ÑtÑÄÑqÑpÑrÑyÑÑÑé disconnect/leave lobby.
        ShowMainMenuButtons();
    }

    public void OnExitPressed()
    {
        Application.Quit();
    }

    // ===== Screen States =====

    public void ShowMainMenuButtons()
    {
        SetActiveSafe(canvasMainMenu, true);
        SetActiveSafe(canvasLoading, false);
        SetActiveSafe(loadingRoot, false);
        SetActiveSafe(canvasGameUi, false);

        ShowOnlyMainPanel(panelMainButtons);
    }

    public void ShowLobby()
    {
        SetActiveSafe(canvasMainMenu, true);
        SetActiveSafe(canvasLoading, false);
        SetActiveSafe(loadingRoot, false);
        SetActiveSafe(canvasGameUi, false);

        ShowOnlyMainPanel(panelLobby);
    }

    public void ShowLoading()
    {
        SetActiveSafe(canvasMainMenu, false);
        SetActiveSafe(canvasLoading, true);
        SetActiveSafe(loadingRoot, true);
        SetActiveSafe(canvasGameUi, false);
    }

    public void ShowGameUi()
    {
        Debug.Log("[GameUiControllerMono] ShowGameUi called");

        SetActiveSafe(canvasMainMenu, false);
        SetActiveSafe(canvasLoading, false);
        SetActiveSafe(loadingRoot, false);
        SetActiveSafe(canvasGameUi, true);
    }

    public void HideAllUi()
    {
        SetActiveSafe(canvasMainMenu, false);
        SetActiveSafe(canvasLoading, false);
        SetActiveSafe(loadingRoot, false);
        SetActiveSafe(canvasGameUi, false);
    }

    private void ShowOnlyMainPanel(GameObject target)
    {
        SetActiveSafe(panelMainButtons, target == panelMainButtons);
        SetActiveSafe(panelPlay, target == panelPlay);
        SetActiveSafe(panelSettings, target == panelSettings);
        SetActiveSafe(panelLobby, target == panelLobby);
    }

    private void SetActiveSafe(GameObject go, bool value)
    {
        if (go != null)
            go.SetActive(value);
    }
}