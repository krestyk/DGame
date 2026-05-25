using Unity.Collections;
using Unity.Entities;
using UnityEngine;
using UnityEngine.InputSystem;

public class PauseMenuControllerMono : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionReference pauseAction;

    [Header("UI")]
    [SerializeField] private GameObject pauseMenuRoot;
    [SerializeField] private GameObject gameplayCanvas;

    private void Awake()
    {
        if (pauseMenuRoot != null)
            pauseMenuRoot.SetActive(false);
    }

    private void OnEnable()
    {
        if (pauseAction == null)
            return;

        pauseAction.action.Enable();
        pauseAction.action.performed += OnPausePerformed;
    }

    private void OnDisable()
    {
        if (pauseAction == null)
            return;

        pauseAction.action.performed -= OnPausePerformed;
        pauseAction.action.Disable();
    }

    private void OnPausePerformed(InputAction.CallbackContext context)
    {
        if (!IsInGame())
            return;

        TogglePauseMenu();
    }

    public void Resume()
    {
        if (pauseMenuRoot != null)
            pauseMenuRoot.SetActive(false);
    }

    public void ExitToMainMenu()
    {
        if (pauseMenuRoot != null)
            pauseMenuRoot.SetActive(false);

        if (SessionResetControllerMono.Instance != null)
            SessionResetControllerMono.Instance.ResetToMainMenu("Manual exit");
    }

    private void TogglePauseMenu()
    {
        if (pauseMenuRoot == null)
            return;

        pauseMenuRoot.SetActive(!pauseMenuRoot.activeSelf);
    }

    private bool IsInGame()
    {
        if (gameplayCanvas != null && !gameplayCanvas.activeInHierarchy)
            return false;

        foreach (World world in World.All)
        {
            if (world == null || !world.IsCreated)
                continue;

            if (!world.Flags.HasFlag(WorldFlags.GameClient))
                continue;

            EntityManager entityManager = world.EntityManager;

            EntityQuery query = entityManager.CreateEntityQuery(
                ComponentType.ReadOnly<MatchState>());

            if (query.IsEmptyIgnoreFilter)
            {
                query.Dispose();
                continue;
            }

            NativeArray<MatchState> states =
                query.ToComponentDataArray<MatchState>(Allocator.Temp);

            bool isInGame = states.Length > 0 && states[0].Phase == MatchPhase.InGame;

            states.Dispose();
            query.Dispose();

            return isInGame;
        }

        return gameplayCanvas != null && gameplayCanvas.activeInHierarchy;
    }
}