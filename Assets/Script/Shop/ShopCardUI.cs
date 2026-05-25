using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class LevelUpRewardCardUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("UI")]
    [SerializeField] private Image iconImage;
    [SerializeField] private TMP_Text numberText;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private Button button;

    [Header("Hover")]
    [SerializeField] private float liftAmount = 45f;
    [SerializeField] private float moveSpeed = 12f;

    private RectTransform _rectTransform;

    private Vector2 _basePosition;
    private bool _mouseHovered;
    private bool _keyboardHeld;

    private int _baseSiblingIndex;

    private int _rewardId;
    private Action<int> _onSelected;

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();

        if (button != null)
            button.onClick.AddListener(OnClicked);
    }

    private void Update()
    {
        if (_rectTransform == null)
            return;

        bool lifted = _mouseHovered || _keyboardHeld;

        Vector2 targetPosition = _basePosition;

        if (lifted)
            targetPosition.y += liftAmount;

        _rectTransform.anchoredPosition = Vector2.Lerp(
            _rectTransform.anchoredPosition,
            targetPosition,
            Time.unscaledDeltaTime * moveSpeed
        );
    }

    private void OnDestroy()
    {
        if (button != null)
            button.onClick.RemoveListener(OnClicked);
    }

    public void Init(
        int rewardId,
        int number,
        string rewardName,
        string description,
        Sprite icon,
        Action<int> onSelected)
    {
        _rewardId = rewardId;
        _onSelected = onSelected;

        if (numberText != null)
        {
            bool hasNumber = number > 0;
            numberText.gameObject.SetActive(hasNumber);
            numberText.text = hasNumber ? number.ToString() : "";
        }

        if (nameText != null)
            nameText.text = rewardName;

        if (descriptionText != null)
            descriptionText.text = description;

        if (iconImage != null)
        {
            iconImage.sprite = icon;
            iconImage.enabled = icon != null;
        }
    }

    public void SetBasePosition(Vector2 position)
    {
        _basePosition = position;

        if (_rectTransform == null)
            _rectTransform = GetComponent<RectTransform>();

        _rectTransform.anchoredPosition = position;
    }

    public void SetBaseSiblingIndex(int index)
    {
        _baseSiblingIndex = index;
        transform.SetSiblingIndex(_baseSiblingIndex);
    }

    public void SetKeyboardHeld(bool held)
    {
        _keyboardHeld = held;

        if (held)
            transform.SetAsLastSibling();
        else if (!_mouseHovered)
            transform.SetSiblingIndex(_baseSiblingIndex);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _mouseHovered = true;
        transform.SetAsLastSibling();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _mouseHovered = false;

        if (!_keyboardHeld)
            transform.SetSiblingIndex(_baseSiblingIndex);
    }

    private void OnClicked()
    {
        _onSelected?.Invoke(_rewardId);
    }
}