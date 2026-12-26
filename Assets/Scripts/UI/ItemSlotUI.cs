using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class ItemSlotUI : MonoBehaviour
{
    [Header("UI参照")]
    [SerializeField] private Image iconImage;          // アイテムアイコン
    [SerializeField] private TextMeshProUGUI nameText; // アイテム名を表示するテキスト
    [SerializeField] private TextMeshProUGUI countText;// 所持数を表示するテキスト
    [SerializeField] private Button slotButton;        // ボタン自身

    private ItemData itemData;
    private Action<ItemData> onSelectedCallback;

    /// <summary>
    /// スロットのセットアップ（アイコン、名前、個数をまとめて表示）
    /// </summary>
    public void Setup(ItemData item, int count, Action<ItemData> onSelected)
    {
        itemData = item;
        onSelectedCallback = onSelected;

        // 1. アイコンの設定
        if (iconImage != null)
        {
            iconImage.sprite = item.icon;
            iconImage.enabled = (item.icon != null);
        }

        // 2. アイテム名の設定（ボタン上に名前を表示）
        if (nameText != null)
        {
            nameText.text = item.itemName;
        }

        // 3. 所持数の設定
        if (countText != null)
        {
            countText.text = $"{count}個";
        }

        // 4. ボタンのクリックイベント設定
        if (slotButton != null)
        {
            slotButton.onClick.RemoveAllListeners();
            slotButton.onClick.AddListener(() =>
            {
                onSelectedCallback?.Invoke(itemData);
            });
        }
    }
}