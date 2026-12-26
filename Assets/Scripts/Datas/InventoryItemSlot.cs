using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryItemSlot : MonoBehaviour
{
    [SerializeField] private Image iconImage;       
    [SerializeField] private TextMeshProUGUI itemNameText;
    [SerializeField] private TextMeshProUGUI itemCountText;
    [SerializeField] private Button slotButton;

    private ItemData currentItem;
    private Action<ItemData> onSelectAction;

    /// <summary>
    /// スロットの表示情報をセットする
    /// </summary>
    public void Setup(ItemData item, int count, Action<ItemData> onSelect)
    {
        currentItem = item;
        onSelectAction = onSelect;

        // アイコン画像の反映
        if (iconImage != null)
        {
            if (item != null && item.icon != null)
            {
                iconImage.sprite = item.icon;
                iconImage.enabled = true; // 画像を表示
            }
            else
            {
                iconImage.enabled = false; // アイコンが無い場合は非表示
            }
        }

        if (itemNameText != null) itemNameText.text = item != null ? item.itemName : "";
        if (itemCountText != null) itemCountText.text = $"{count}個";

        if (slotButton != null)
        {
            slotButton.onClick.RemoveAllListeners();
            slotButton.onClick.AddListener(OnClickSlot);
        }
    }

    private void OnClickSlot()
    {
        onSelectAction?.Invoke(currentItem);
    }
}