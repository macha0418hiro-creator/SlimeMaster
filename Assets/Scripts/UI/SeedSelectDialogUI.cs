using System;
using System.Collections.Generic;
using UnityEngine;

public class SeedSelectDialogUI : MonoBehaviour
{
    [Header("データ参照")]
    [SerializeField] private InventoryManager inventoryManager;
    [SerializeField] private List<CropData> allCrops = new List<CropData>();

    [Header("UI参照")]
    [SerializeField] private Transform contentParent;
    [SerializeField] private GameObject seedSlotPrefab;

    private Action<CropData> onCropSelectedCallback;

    // パネルが開いたタイミングで自動的にリストを更新
    private void OnEnable()
    {
        RefreshList();
    }

    /// <summary>
    /// 種が選択された時のコールバックを登録するセットアップ
    /// </summary>
    public void Setup(Action<CropData> onSelect)
    {
        onCropSelectedCallback = onSelect;
    }

    public void RefreshList()
    {
        if (contentParent == null || inventoryManager == null) return;

        // 既存のスロットをクリア
        foreach (Transform child in contentParent)
        {
            Destroy(child.gameObject);
        }

        // 所持している種アイテムのみボタン生成
        foreach (var crop in allCrops)
        {
            if (crop == null || crop.seedItem == null) continue;

            int count = inventoryManager.GetItemCount(crop.seedItem);
            if (count > 0)
            {
                if (seedSlotPrefab == null) continue;

                GameObject slotObj = Instantiate(seedSlotPrefab, contentParent);
                InventoryItemSlot slot = slotObj.GetComponent<InventoryItemSlot>();

                if (slot != null)
                {
                    CropData targetCrop = crop;
                    slot.Setup(crop.seedItem, count, (itemData) =>
                    {
                        OnSelectCrop(targetCrop);
                    });
                }
            }
        }
    }

    private void OnSelectCrop(CropData crop)
    {
        onCropSelectedCallback?.Invoke(crop);
        gameObject.SetActive(false); // 選択完了時は閉じる
    }
}