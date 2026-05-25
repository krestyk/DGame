using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ShopPanelUI : MonoBehaviour
{
    [Header("Database")]
    [SerializeField] private ShopDatabaseAsset shopDatabase;

    [Header("Cards UI")]
    [SerializeField] private Transform cardsRoot;
    [SerializeField] private LevelUpRewardCardUI cardPrefab;

    [Header("Reroll")]
    [SerializeField] private Button rerollButton;
    [SerializeField] private TMP_Text rerollPriceText;
    [SerializeField] private int baseRerollCost = 10;
    [SerializeField] private int rerollCostIncrease = 5;

    [Header("Shop Upgrades")]
    [SerializeField] private Button addSlotButton;
    [SerializeField] private TMP_Text addSlotPriceText;
    [SerializeField] private int baseAddSlotCost = 50;

    [SerializeField] private Button increaseRarityButton;
    [SerializeField] private TMP_Text increaseRarityPriceText;
    [SerializeField] private int baseIncreaseRarityCost = 75;

    [SerializeField] private float upgradeCostMultiplier = 2.2f;

    [Header("Shop Rules")]
    [SerializeField] private int shopSlotCount = 3;

    [Header("Keyboard")]
    [SerializeField] private int maxKeyboardCards = 5;
    [SerializeField] private float maxKeyHoldTime = 2f;

    [Header("Card Layout")]
    [SerializeField] private float normalSpacing = 25f;
    [SerializeField] private float minCardStep = 65f;

    private readonly List<LevelUpRewardCardUI> _cards = new();
    private readonly List<ShopItemDefinitionAsset> _currentItems = new();

    private int _heldKeyIndex = -1;
    private float _heldKeyTimer;

    private int _rerollCount;
    private int _addSlotCost;
    private int _increaseRarityCost;
    private int _rarityLevel;

    private int CurrentRerollCost => baseRerollCost + _rerollCount * rerollCostIncrease;

    private void Awake()
    {
        _addSlotCost = baseAddSlotCost;
        _increaseRarityCost = baseIncreaseRarityCost;

        if (rerollButton != null)
            rerollButton.onClick.AddListener(OnRerollClicked);

        if (addSlotButton != null)
            addSlotButton.onClick.AddListener(OnAddSlotClicked);

        if (increaseRarityButton != null)
            increaseRarityButton.onClick.AddListener(OnIncreaseRarityClicked);
    }

    private void Start()
    {
        RollShop();
        RefreshAllTexts();
    }

    private void Update()
    {
        HandleKeyboardSelection();
    }

    private void OnDestroy()
    {
        if (rerollButton != null)
            rerollButton.onClick.RemoveListener(OnRerollClicked);

        if (addSlotButton != null)
            addSlotButton.onClick.RemoveListener(OnAddSlotClicked);

        if (increaseRarityButton != null)
            increaseRarityButton.onClick.RemoveListener(OnIncreaseRarityClicked);
    }

    private void OnRerollClicked()
    {
        int cost = CurrentRerollCost;

        _rerollCount++;

        RollShop();
        RefreshAllTexts();
    }

    private void OnAddSlotClicked()
    {
        shopSlotCount++;

        _addSlotCost = Mathf.CeilToInt(_addSlotCost * upgradeCostMultiplier);

        RollShop();
        RefreshAllTexts();
    }

    private void OnIncreaseRarityClicked()
    {
        _rarityLevel++;

        _increaseRarityCost = Mathf.CeilToInt(_increaseRarityCost * upgradeCostMultiplier);

        RefreshAllTexts();
    }

    private void RollShop()
    {
        _currentItems.Clear();

        if (shopDatabase == null || shopDatabase.Items == null || shopDatabase.Items.Length == 0)
        {
            RebuildCards();
            return;
        }

        List<ShopItemDefinitionAsset> validItems = new();

        for (int i = 0; i < shopDatabase.Items.Length; i++)
        {
            if (shopDatabase.Items[i] != null)
                validItems.Add(shopDatabase.Items[i]);
        }

        if (validItems.Count == 0)
        {
            RebuildCards();
            return;
        }

        for (int i = 0; i < shopSlotCount; i++)
        {
            int randomIndex = Random.Range(0, validItems.Count);
            _currentItems.Add(validItems[randomIndex]);
        }

        RebuildCards();
    }

    private void RefreshAllTexts()
    {
        if (rerollPriceText != null)
            rerollPriceText.text = $"Roll: {CurrentRerollCost}";

        if (addSlotPriceText != null)
            addSlotPriceText.text = $"Add Card: {_addSlotCost}";

        if (increaseRarityPriceText != null)
            increaseRarityPriceText.text = $"Rarity Lv.{_rarityLevel}: {_increaseRarityCost}";
    }

    private void HandleKeyboardSelection()
    {
        if (_currentItems.Count == 0)
            return;

        Keyboard keyboard = Keyboard.current;

        if (keyboard == null)
            return;

        int pressedIndex = GetPressedNumberIndex(keyboard);
        int releasedIndex = GetReleasedNumberIndex(keyboard);

        if (_heldKeyIndex == -1 && pressedIndex != -1)
            StartHoldingKey(pressedIndex);

        if (_heldKeyIndex != -1)
        {
            _heldKeyTimer += Time.unscaledDeltaTime;

            if (_heldKeyTimer >= maxKeyHoldTime)
            {
                CancelHoldingKey();
                return;
            }
        }

        if (_heldKeyIndex != -1 && releasedIndex == _heldKeyIndex)
        {
            int selectedIndex = _heldKeyIndex;
            float holdTime = _heldKeyTimer;

            CancelHoldingKey();

            if (holdTime < maxKeyHoldTime)
                TrySelectByIndex(selectedIndex);
        }
    }

    private void StartHoldingKey(int index)
    {
        if (index < 0 || index >= _cards.Count)
            return;

        if (index >= maxKeyboardCards)
            return;

        _heldKeyIndex = index;
        _heldKeyTimer = 0f;

        _cards[index].SetKeyboardHeld(true);
    }

    private void CancelHoldingKey()
    {
        if (_heldKeyIndex >= 0 && _heldKeyIndex < _cards.Count)
            _cards[_heldKeyIndex].SetKeyboardHeld(false);

        _heldKeyIndex = -1;
        _heldKeyTimer = 0f;
    }

    private int GetPressedNumberIndex(Keyboard keyboard)
    {
        if (keyboard.digit1Key.wasPressedThisFrame || keyboard.numpad1Key.wasPressedThisFrame)
            return 0;

        if (keyboard.digit2Key.wasPressedThisFrame || keyboard.numpad2Key.wasPressedThisFrame)
            return 1;

        if (keyboard.digit3Key.wasPressedThisFrame || keyboard.numpad3Key.wasPressedThisFrame)
            return 2;

        if (keyboard.digit4Key.wasPressedThisFrame || keyboard.numpad4Key.wasPressedThisFrame)
            return 3;

        if (keyboard.digit5Key.wasPressedThisFrame || keyboard.numpad5Key.wasPressedThisFrame)
            return 4;

        return -1;
    }

    private int GetReleasedNumberIndex(Keyboard keyboard)
    {
        if (keyboard.digit1Key.wasReleasedThisFrame || keyboard.numpad1Key.wasReleasedThisFrame)
            return 0;

        if (keyboard.digit2Key.wasReleasedThisFrame || keyboard.numpad2Key.wasReleasedThisFrame)
            return 1;

        if (keyboard.digit3Key.wasReleasedThisFrame || keyboard.numpad3Key.wasReleasedThisFrame)
            return 2;

        if (keyboard.digit4Key.wasReleasedThisFrame || keyboard.numpad4Key.wasReleasedThisFrame)
            return 3;

        if (keyboard.digit5Key.wasReleasedThisFrame || keyboard.numpad5Key.wasReleasedThisFrame)
            return 4;

        return -1;
    }

    private void RebuildCards()
    {
        for (int i = 0; i < _cards.Count; i++)
        {
            if (_cards[i] != null)
                Destroy(_cards[i].gameObject);
        }

        _cards.Clear();

        if (cardsRoot == null || cardPrefab == null)
            return;

        int count = _currentItems.Count;

        if (count == 0)
            return;

        RectTransform prefabRect = cardPrefab.GetComponent<RectTransform>();
        float actualCardWidth = prefabRect != null ? prefabRect.rect.width : 220f;

        RectTransform rootRect = cardsRoot as RectTransform;
        float holderWidth = rootRect != null ? rootRect.rect.width : 1000f;

        float normalStep = actualCardWidth + normalSpacing;
        float step = normalStep;

        if (count > 1)
        {
            float normalTotalWidth = actualCardWidth + normalStep * (count - 1);

            if (normalTotalWidth > holderWidth)
            {
                step = (holderWidth - actualCardWidth) / (count - 1);
                step = Mathf.Max(step, minCardStep);
            }
        }

        float totalWidth = actualCardWidth + step * (count - 1);
        float startX = -totalWidth * 0.5f + actualCardWidth * 0.5f;

        for (int i = 0; i < count; i++)
        {
            ShopItemDefinitionAsset item = _currentItems[i];

            LevelUpRewardCardUI card = Instantiate(cardPrefab, cardsRoot);

            RectTransform rect = card.GetComponent<RectTransform>();

            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.localScale = Vector3.one;
            rect.localRotation = Quaternion.identity;

            float x = startX + i * step;
            Vector2 position = new Vector2(x, 0f);

            int keyboardNumber = i < maxKeyboardCards ? i + 1 : -1;

            string description = item.Description + $"\n\nPrice: {item.Price}";

            card.Init(
                item.ItemId,
                keyboardNumber,
                item.DisplayName,
                description,
                item.Icon,
                OnItemSelected
            );

            card.SetBasePosition(position);
            card.SetBaseSiblingIndex(i);

            _cards.Add(card);
        }
    }

    private void TrySelectByIndex(int index)
    {
        if (index < 0 || index >= _currentItems.Count)
            return;

        if (index >= maxKeyboardCards)
            return;

        OnItemSelected(_currentItems[index].ItemId);
    }

    private void OnItemSelected(int itemId)
    {
        ClientShopContextMono context = ClientShopContextMono.Instance;

        if (context == null || !context.IsReady)
            return;

        ShopItemDefinitionAsset item = FindCurrentItem(itemId);

        if (item == null)
            return;

        if (!context.TryGetLocalMoney(out int money))
            return;

        if (money < item.Price)
            return;

        bool sent = context.TrySendBuyItemRpc(itemId);

        if (!sent)
            return;

        RemoveOneItemFromShop(itemId);
    }

    private ShopItemDefinitionAsset FindCurrentItem(int itemId)
    {
        for (int i = 0; i < _currentItems.Count; i++)
        {
            ShopItemDefinitionAsset item = _currentItems[i];

            if (item == null)
                continue;

            if (item.ItemId == itemId)
                return item;
        }

        return null;
    }

    private void RemoveOneItemFromShop(int itemId)
    {
        for (int i = 0; i < _currentItems.Count; i++)
        {
            if (_currentItems[i] == null)
                continue;

            if (_currentItems[i].ItemId != itemId)
                continue;

            _currentItems.RemoveAt(i);
            break;
        }

        CancelHoldingKey();
        RebuildCards();
    }
}