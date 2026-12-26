using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum ShopMode
{
    Buy,  // 購入
    Sell  // 売却
}

public enum SortOption
{
    Default,     // デフォルト順
    PriceAsc,    // 価格が安い順
    PriceDesc    // 価格が高い順
}

public class ShopUI : MonoBehaviour
{
    [Header("システム参照")]
    [SerializeField] private InventoryManager inventoryManager;
    [SerializeField] private List<ItemData> shopCatalog = new List<ItemData>(); // 店で売っている全アイテムリスト

    [Header("所持金表示")]
    [SerializeField] private TextMeshProUGUI playerGoldText;

    [Header("モード・フィルターUI")]
    [SerializeField] private Button buyTabButton;
    [SerializeField] private Button sellTabButton;
    [SerializeField] private TextMeshProUGUI shopModeTitleText; // 「現在のモード」を表示するテキスト (例: [購入モード])
    [SerializeField] private TMP_Dropdown filterDropdown; // カテゴリ絞り込み
    [SerializeField] private TMP_Dropdown sortDropdown;   // 価格ソート

    [Header("上部：詳細表示＆個数入力")]
    [SerializeField] private GameObject detailPanelGroup; // ※現在は枠・固定要素含む全体として使用
    [SerializeField] private Image detailIconImage;
    [SerializeField] private TextMeshProUGUI detailNameText;
    [SerializeField] private TextMeshProUGUI detailTypeText;
    [SerializeField] private TextMeshProUGUI detailDescriptionText;
    [SerializeField] private TextMeshProUGUI detailUnitPriceText; // 単価
    [SerializeField] private TextMeshProUGUI detailTotalPriceText;// 合計金額
    [SerializeField] private TextMeshProUGUI countText;           // 取引個数表示
    [SerializeField] private Button countMinusButton;
    [SerializeField] private Button countPlusButton;
    [SerializeField] private Button executeActionButton;           // 「購入」または「売却」確定ボタン
    [SerializeField] private TextMeshProUGUI actionButtonText;     // ボタン上の文字（"購入" / "売却"）

    [Header("下部：リスト用")]
    [SerializeField] private Transform contentParent;
    [SerializeField] private GameObject shopSlotPrefab;

    // 内部状態管理
    private ShopMode currentMode = ShopMode.Buy;
    private ItemType? selectedFilterType = null; // nullなら「すべて」
    private SortOption currentSort = SortOption.Default;
    private ItemData selectedItem;
    private int tradeCount = 1;

    private void Start()
    {
        // ボタンイベントのバインド
        if (buyTabButton != null) buyTabButton.onClick.AddListener(() => SetShopMode(ShopMode.Buy));
        if (sellTabButton != null) sellTabButton.onClick.AddListener(() => SetShopMode(ShopMode.Sell));
        if (countMinusButton != null) countMinusButton.onClick.AddListener(() => ChangeCount(-1));
        if (countPlusButton != null) countPlusButton.onClick.AddListener(() => ChangeCount(1));
        if (executeActionButton != null) executeActionButton.onClick.AddListener(OnExecuteTrade);

        // ドロップダウンの設定
        SetupDropdowns();

        // 起動時に初期状態として「購入」モードをセット
        SetShopMode(ShopMode.Buy);
    }

    private void OnEnable()
    {
        if (PlayerDataManager.Instance != null)
        {
            PlayerDataManager.Instance.OnGoldChanged += UpdateGoldUI;
            UpdateGoldUI(PlayerDataManager.Instance.CurrentGold);
        }

        SetShopMode(currentMode);
    }

    private void OnDisable()
    {
        if (PlayerDataManager.Instance != null)
        {
            PlayerDataManager.Instance.OnGoldChanged -= UpdateGoldUI;
        }
    }

    private void SetupDropdowns()
    {
        if (filterDropdown != null)
        {
            filterDropdown.onValueChanged.RemoveAllListeners();
            filterDropdown.onValueChanged.AddListener(OnFilterChanged);
        }

        if (sortDropdown != null)
        {
            sortDropdown.onValueChanged.RemoveAllListeners();
            sortDropdown.onValueChanged.AddListener(OnSortChanged);
        }
    }

    /// <summary>
    /// 購入／売却モードの切替
    /// </summary>
    public void SetShopMode(ShopMode mode)
    {
        currentMode = mode;

        // 1. モード表示テキストの更新
        if (shopModeTitleText != null)
        {
            shopModeTitleText.text = currentMode == ShopMode.Buy ? "【購入モード】" : "【売却モード】";
        }

        // 2. アクションボタン（確定ボタン）テキストの更新
        if (actionButtonText != null)
        {
            actionButtonText.text = currentMode == ShopMode.Buy ? "購入" : "売却";
        }

        // 3. タブボタンの強調表示（選択中を非活性にするなど視覚的演出）
        if (buyTabButton != null) buyTabButton.interactable = (currentMode != ShopMode.Buy);
        if (sellTabButton != null) sellTabButton.interactable = (currentMode != ShopMode.Sell);

        RefreshShopUI();
    }

    /// <summary>
    /// ショップ画面全体の再描画
    /// </summary>
    public void RefreshShopUI()
    {
        // 1. スロットのクリア
        foreach (Transform child in contentParent)
        {
            Destroy(child.gameObject);
        }

        // 2. モードに応じた元データリストの準備
        List<ItemData> targetList = new List<ItemData>();
        if (currentMode == ShopMode.Buy)
        {
            targetList = new List<ItemData>(shopCatalog);
        }
        else // Sellモード（所持アイテムのみ表示）
        {
            var inventoryItems = inventoryManager.GetInventoryList();
            targetList = inventoryItems.Where(e => e.count > 0).Select(e => e.item).ToList();
        }

        // 3. カテゴリ絞り込み（フィルター）
        if (selectedFilterType.HasValue)
        {
            targetList = targetList.Where(item => item.itemType == selectedFilterType.Value).ToList();
        }

        // 4. 金額ソート
        switch (currentSort)
        {
            case SortOption.PriceAsc:
                targetList = targetList.OrderBy(i => currentMode == ShopMode.Buy ? i.buyPrice : i.sellPrice).ToList();
                break;
            case SortOption.PriceDesc:
                targetList = targetList.OrderByDescending(i => currentMode == ShopMode.Buy ? i.buyPrice : i.sellPrice).ToList();
                break;
        }

        // 5. スロットの生成
        ItemData firstItem = null;
        foreach (var item in targetList)
        {
            int price = currentMode == ShopMode.Buy ? item.buyPrice : item.sellPrice;
            int ownedCount = inventoryManager.GetItemCount(item);

            GameObject slotObj = Instantiate(shopSlotPrefab, contentParent);
            ShopItemSlotUI slot = slotObj.GetComponent<ShopItemSlotUI>();
            slot.Setup(item, price, ownedCount, OnSelectItem);

            if (firstItem == null) firstItem = item;
        }

        // 6. 詳細パネルの選択処理
        if (selectedItem != null && targetList.Contains(selectedItem))
        {
            OnSelectItem(selectedItem);
        }
        else if (firstItem != null)
        {
            OnSelectItem(firstItem);
        }
        else
        {
            // リストが空になってもパネルを消さず、選択情報だけクリアする
            ClearDetailPanel();
        }

        if (PlayerDataManager.Instance != null)
        {
            UpdateGoldUI(PlayerDataManager.Instance.CurrentGold);
        }
    }

    /// <summary>
    /// アイテム選択時の処理
    /// </summary>
    private void OnSelectItem(ItemData item)
    {
        selectedItem = item;
        tradeCount = 1;

        if (detailNameText != null) detailNameText.text = item.itemName;
        if (detailTypeText != null) detailTypeText.text = GetItemTypeName(item.itemType);
        if (detailDescriptionText != null) detailDescriptionText.text = item.description;

        if (detailIconImage != null)
        {
            detailIconImage.sprite = item.icon;
            detailIconImage.enabled = (item.icon != null);
        }

        // ボタン類を操作可能にする
        if (countMinusButton != null) countMinusButton.interactable = true;
        if (countPlusButton != null) countPlusButton.interactable = true;
        if (executeActionButton != null) executeActionButton.interactable = true;

        UpdateTradePriceUI();
    }

    /// <summary>
    /// 取引個数の変更 (+1, -1)
    /// </summary>
    private void ChangeCount(int amount)
    {
        if (selectedItem == null || PlayerDataManager.Instance == null) return;

        SoundManager.Instance.PlaySE(SoundType.SeType.Click);

        int newCount = tradeCount + amount;

        if (currentMode == ShopMode.Buy)
        {
            int maxCanBuy = PlayerDataManager.Instance.CurrentGold / Mathf.Max(1, selectedItem.buyPrice);
            newCount = Mathf.Clamp(newCount, 1, Mathf.Max(1, maxCanBuy));
        }
        else // Sell
        {
            int ownedCount = inventoryManager.GetItemCount(selectedItem);
            newCount = Mathf.Clamp(newCount, 1, Mathf.Max(1, ownedCount));
        }

        tradeCount = newCount;
        UpdateTradePriceUI();
    }

    /// <summary>
    /// 詳細パネルの金額・個数表示更新
    /// </summary>
    private void UpdateTradePriceUI()
    {
        if (selectedItem == null) return;

        int unitPrice = currentMode == ShopMode.Buy ? selectedItem.buyPrice : selectedItem.sellPrice;
        int totalPrice = unitPrice * tradeCount;

        if (countText != null) countText.text = tradeCount.ToString();
        if (detailUnitPriceText != null) detailUnitPriceText.text = $"単価: {unitPrice:N0} G";
        if (detailTotalPriceText != null) detailTotalPriceText.text = $"合計: {totalPrice:N0} G";
    }

    /// <summary>
    /// 購入／売却の実行処理
    /// </summary>
    private void OnExecuteTrade()
    {
        if (selectedItem == null || tradeCount <= 0 || PlayerDataManager.Instance == null) return;

        int unitPrice = currentMode == ShopMode.Buy ? selectedItem.buyPrice : selectedItem.sellPrice;
        int totalPrice = unitPrice * tradeCount;

        if (currentMode == ShopMode.Buy)
        {
            if (PlayerDataManager.Instance.ConsumeGold(totalPrice))
            {
                inventoryManager.AddItem(selectedItem, tradeCount);
                Debug.Log($"{selectedItem.itemName} を {tradeCount}個 購入しました！");

                SoundManager.Instance.PlaySE(SoundType.SeType.Get);
            }
        }
        else // Sell
        {
            int ownedCount = inventoryManager.GetItemCount(selectedItem);
            if (ownedCount < tradeCount)
            {
                Debug.Log("所持数が足りません！");

                return;
            }

            inventoryManager.ConsumeItem(selectedItem, tradeCount);
            PlayerDataManager.Instance.AddGold(totalPrice);
            Debug.Log($"{selectedItem.itemName} を {tradeCount}個 売却しました！");

            SoundManager.Instance.PlaySE(SoundType.SeType.Get);
        }

        RefreshShopUI();
    }

    /// <summary>
    /// アイテムがない（すべて売り切った等）場合の表示クリア処理
    /// </summary>
    private void ClearDetailPanel()
    {
        selectedItem = null;

        // パネル全体（SetActive）を消さず、テキストや画像の表示だけクリアする
        if (detailNameText != null) detailNameText.text = "----";
        if (detailTypeText != null) detailTypeText.text = "----";
        if (detailDescriptionText != null) detailDescriptionText.text = "対象のアイテムがありません。";
        if (detailIconImage != null) detailIconImage.enabled = false;

        if (countText != null) countText.text = "0";
        if (detailUnitPriceText != null) detailUnitPriceText.text = "単価: 0 G";
        if (detailTotalPriceText != null) detailTotalPriceText.text = "合計: 0 G";

        // アイテムがない時は売買・個数変更ボタンを反応しないように無効化
        if (countMinusButton != null) countMinusButton.interactable = false;
        if (countPlusButton != null) countPlusButton.interactable = false;
        if (executeActionButton != null) executeActionButton.interactable = false;
    }

    private void UpdateGoldUI(int gold)
    {
        if (playerGoldText != null)
        {
            playerGoldText.text = $"所持金\n {gold:N0} G";
        }
    }

    // --- フィルター & ソート処理 ---
    private void OnFilterChanged(int index)
    {
        switch (index)
        {
            case 1: selectedFilterType = ItemType.Seed; break;
            case 2: selectedFilterType = ItemType.Adaptation; break;
            case 3: selectedFilterType = ItemType.Material; break;
            case 4: selectedFilterType = ItemType.Consumable; break;
            case 5: selectedFilterType = ItemType.Other; break;
            default: selectedFilterType = null; break; // すべて
        }
        RefreshShopUI();
    }

    private void OnSortChanged(int index)
    {
        switch (index)
        {
            case 1: currentSort = SortOption.PriceAsc; break;
            case 2: currentSort = SortOption.PriceDesc; break;
            default: currentSort = SortOption.Default; break;
        }
        RefreshShopUI();
    }

    private string GetItemTypeName(ItemType type)
    {
        switch (type)
        {
            case ItemType.Seed: return "種アイテム";
            case ItemType.Adaptation: return "適応アイテム";
            case ItemType.Material: return "換金アイテム";
            case ItemType.Consumable: return "消費アイテム";
            default: return "一般アイテム";
        }
    }
}