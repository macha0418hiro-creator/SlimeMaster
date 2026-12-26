using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ItemSelectUI : MonoBehaviour
{
    [Header("UI参照")]
    [SerializeField] private Transform contentParent;   // ScrollViewのContent
    [SerializeField] private GameObject itemSlotPrefab; // ItemSlotButtonのプレハブ

    [Header("適応画面UIへの参照")]
    [SerializeField] private AdaptationUI adaptationUI;

    [Header("インベントリ参照（実際の所持アイテムを取得するため）")]
    [SerializeField] private InventoryManager inventoryManager;

    [Header("予備：テスト用所持アイテムリスト（インベントリがない場合のフォールバック）")]
    [SerializeField] private List<ItemData> testOwnedItems = new List<ItemData>();

    private void OnEnable()
    {
        // パネルが表示（SetActive(true)）されたタイミングで一覧を最新表示する
        RefreshList();
    }

    /// <summary>
    /// アイテム一覧の描画更新（Adaptationタイプに絞り込み ＆ ID昇順ソート）
    /// </summary>
    public void RefreshList()
    {
        if (contentParent == null || itemSlotPrefab == null) return;

        // 既存の要素をクリア
        foreach (Transform child in contentParent)
        {
            Destroy(child.gameObject);
        }

        // 1. 所持アイテムのデータを収集
        Dictionary<ItemData, int> itemsToShow = new Dictionary<ItemData, int>();

        if (inventoryManager != null)
        {
            var inventoryList = inventoryManager.GetInventoryList();
            foreach (var entry in inventoryList)
            {
                if (entry.item != null && entry.count > 0)
                {
                    itemsToShow[entry.item] = entry.count;
                }
            }
        }
        else
        {
            foreach (var item in testOwnedItems)
            {
                if (item != null)
                {
                    itemsToShow[item] = 1;
                }
            }
        }

        // ==========================================
        // ★ 2. 条件フィルタリング & 昇順ソート
        // ==========================================
        var filteredAndSortedList = itemsToShow
            .Where(pair => pair.Key.itemType == ItemType.Adaptation) // ① itemType が Adaptation のものに絞り込み
            .OrderBy(pair => {
                // ② ID（例: itemId）の文字列から数字部分を抽出して数値として昇順ソート（文字列ならそのまま .itemId）
                string idStr = pair.Key.itemId ?? ""; // ※ItemData側のフィールド名が異なる場合は修正してください
                string numOnly = System.Text.RegularExpressions.Regex.Replace(idStr, "[^0-9]", "");
                return int.TryParse(numOnly, out int idNum) ? idNum : int.MaxValue;
            })
            .ToList();

        // 3. 絞り込み・ソートされたアイテム分だけスロットを生成
        foreach (var pair in filteredAndSortedList)
        {
            ItemData item = pair.Key;
            int count = pair.Value;

            GameObject slotObj = Instantiate(itemSlotPrefab, contentParent);
            ItemSlotUI slotUI = slotObj.GetComponent<ItemSlotUI>();

            if (slotUI != null)
            {
                slotUI.Setup(item, count, (selectedItem) =>
                {
                    // 1. 選択したアイテムをAdaptationUIにセット
                    if (adaptationUI != null)
                    {
                        adaptationUI.SetSelectedItem(selectedItem);
                    }

                    // 2. 自身を非表示にする（ポップアップを閉じる）
                    gameObject.SetActive(false);
                });
            }
        }
    }
}