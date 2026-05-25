using UnityEngine;

public class LobbySelectionPanelMono : MonoBehaviour
{
    [Header("Selection")]
    [SerializeField] private LobbySelectionKind selectionKind;
    [SerializeField] private LobbySelectionDatabase database;

    [Header("UI")]
    [SerializeField] private Transform contentRoot;
    [SerializeField] private LobbySelectionButtonMono buttonPrefab;

    private bool _built;

    private void Start()
    {
        Build();
    }

    public void Build()
    {
        if (_built)
            return;

        if (database == null || contentRoot == null || buttonPrefab == null)
            return;

        for (int i = contentRoot.childCount - 1; i >= 0; i--)
            Destroy(contentRoot.GetChild(i).gameObject);

        LobbySelectionDatabase.Entry[] entries = database.Entries;

        if (entries == null)
            return;

        for (int i = 0; i < entries.Length; i++)
        {
            LobbySelectionButtonMono button = Instantiate(buttonPrefab, contentRoot);
            button.Init(entries[i], OnOptionSelected);
        }

        _built = true;
    }

    private void OnOptionSelected(int selectedId)
    {
        LobbyClientContextMono context = LobbyClientContextMono.Instance;

        if (context == null || !context.IsReady)
            return;

        switch (selectionKind)
        {
            case LobbySelectionKind.Character:
                context.TrySendSelectCharacterRpc(selectedId);
                break;

            case LobbySelectionKind.BasicAttack:
                context.TrySendSelectBasicAttackRpc(selectedId);
                break;
        }
    }
}