using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    [Header("データ参照")]
    [SerializeField] private InventoryManager inventoryManager;

    [Header("所持金表示")]
    [SerializeField] private TextMeshProUGUI playerGoldText;   // 追加: 持ち物画面の所持金テキスト

    [Header("スライドリスト用")]
    [SerializeField] private Transform contentParent;          // ScrollViewのContent
    [SerializeField] private GameObject itemSlotPrefab;        // InventoryItemSlot のプレハブ

    [Header("詳細表示パネル用")]
    [SerializeField] private Image detailIconImage;
    [SerializeField] private TextMeshProUGUI detailNameText;
    [SerializeField] private TextMeshProUGUI detailTypeText;
    [SerializeField] private TextMeshProUGUI detailDescriptionText;
    [SerializeField] private GameObject detailPanelGroup;      // 未選択時に非表示にする場合

    private ItemData selectedItem;

    private void OnEnable()
    {
        // PlayerDataManagerの所持金変動イベントを購読
        if (PlayerDataManager.Instance != null)
        {
            PlayerDataManager.Instance.OnGoldChanged += UpdateGoldUI;
            UpdateGoldUI(PlayerDataManager.Instance.CurrentGold);
        }

        RefreshInventoryUI();
    }

    private void OnDisable()
    {
        // イベントの購読解除
        if (PlayerDataManager.Instance != null)
        {
            PlayerDataManager.Instance.OnGoldChanged -= UpdateGoldUI;
        }
    }

    /// <summary>
    /// リストと詳細パネルの全表示を更新する
    /// </summary>
    public void RefreshInventoryUI()
    {
        // 1. 既存のスロットオブジェクトを削除
        foreach (Transform child in contentParent)
        {
            Destroy(child.gameObject);
        }

        List<InventoryManager.InventoryEntry> items = inventoryManager.GetInventoryList();

        ItemData firstValidItem = null;

        // 2. 所持アイテムの数だけスロットを動적生成
        foreach (var entry in items)
        {
            if (entry.count <= 0) continue;

            GameObject slotObj = Instantiate(itemSlotPrefab, contentParent);
            InventoryItemSlot slot = slotObj.GetComponent<InventoryItemSlot>();

            slot.Setup(entry.item, entry.count, OnSelectSlot);

            if (firstValidItem == null)
            {
                firstValidItem = entry.item;
            }
        }

        // 3. 最初のアイテムを選択状態にする
        if (firstValidItem != null)
        {
            OnSelectSlot(firstValidItem);
        }
        else
        {
            ClearDetailPanel();
        }
    }

    /// <summary>
    /// スロットがクリックされた時に呼ばれる（詳細画面の更新）
    /// </summary>
    private void OnSelectSlot(ItemData item)
    {
        selectedItem = item;

        if (detailPanelGroup != null) detailPanelGroup.SetActive(true);

        if (detailIconImage != null)
        {
            detailIconImage.sprite = item.icon;
            detailIconImage.enabled = (item.icon != null);
        }

        if (detailNameText != null) detailNameText.text = item.itemName;
        if (detailTypeText != null) detailTypeText.text = GetItemTypeName(item.itemType);
        if (detailDescriptionText != null) detailDescriptionText.text = item.description;
    }

    /// <summary>
    /// 所持アイテムが0個の時の詳細パネル初期化
    /// </summary>
    private void ClearDetailPanel()
    {
        selectedItem = null;
        if (detailPanelGroup != null) detailPanelGroup.SetActive(false);
    }

    // PlayerDataManager のイベントから呼ばれる所持金UI更新メソッド
    private void UpdateGoldUI(int gold)
    {
        if (playerGoldText != null)
        {
            playerGoldText.text = $"所持金\n {gold:N0} G";
        }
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