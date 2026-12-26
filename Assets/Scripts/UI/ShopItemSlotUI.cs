using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopItemSlotUI : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI priceText;
    [SerializeField] private TextMeshProUGUI countText; // 所持数（売却時や参照用）
    [SerializeField] private Button selectButton;

    private ItemData currentItem;
    private Action<ItemData> onClickCallback;

    public void Setup(ItemData item, int price, int ownedCount, Action<ItemData> onClick)
    {
        currentItem = item;
        onClickCallback = onClick;

        if (nameText != null) nameText.text = item.itemName;
        if (priceText != null) priceText.text = $"{price:N0} G";
        if (countText != null) countText.text = ownedCount > 0 ? $"{ownedCount}個" : "";

        if (iconImage != null)
        {
            iconImage.sprite = item.icon;
            iconImage.enabled = (item.icon != null);
        }

        if (selectButton != null)
        {
            selectButton.onClick.RemoveAllListeners();
            selectButton.onClick.AddListener(() => onClickCallback?.Invoke(currentItem));
        }
    }
}