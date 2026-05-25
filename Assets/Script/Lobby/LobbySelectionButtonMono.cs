using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LobbySelectionButtonMono : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Button button;
    [SerializeField] private Image iconImage;
    [SerializeField] private TMP_Text nameText;

    private int _id;
    private Action<int> _onClicked;

    private void Awake()
    {
        if (button != null)
            button.onClick.AddListener(OnClicked);
    }

    private void OnDestroy()
    {
        if (button != null)
            button.onClick.RemoveListener(OnClicked);
    }

    public void Init(LobbySelectionDatabase.Entry entry, Action<int> onClicked)
    {
        _id = entry.Id;
        _onClicked = onClicked;

        if (iconImage != null)
            iconImage.sprite = entry.Icon;

        if (nameText != null)
            nameText.text = entry.DisplayName;
    }

    private void OnClicked()
    {
        _onClicked?.Invoke(_id);
    }
}