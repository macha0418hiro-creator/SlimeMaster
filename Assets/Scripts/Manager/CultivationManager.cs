using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CultivationManager : MonoBehaviour
{
    [Header("外部参照")]
    [SerializeField] private InventoryManager inventoryManager;
    [SerializeField] private SeedSelectDialogUI seedSelectDialog;

    [Header("プレイヤー情報（お金）")]
    [SerializeField] private TextMeshProUGUI goldText;
    // ローカルの playerGold 変数は廃止し、PlayerDataManager.Instance を利用します

    [Header("鉢（プランター）設定")]
    [SerializeField] private List<PotSlotUI> potSlots = new List<PotSlotUI>();
    [SerializeField] private int unlockedPotCount = 3;
    [SerializeField] private int unlockCost = 500;
    [SerializeField] private Button unlockPotButton;
    [SerializeField] private TextMeshProUGUI unlockCostText;

    [Header("植え付け（種選択）用UI")]
    [SerializeField] private Button plantButton;
    [SerializeField] private TextMeshProUGUI selectedCropText;
    [SerializeField] private Image selectedSeedIconImage;

    private CropData selectedCrop;

    private void Start()
    {
        // 鉢の初期化
        for (int i = 0; i < potSlots.Count; i++)
        {
            potSlots[i].Setup(i, OnHarvestPot);

            if (i < unlockedPotCount)
            {
                potSlots[i].UnlockPot();
            }
        }

        // 種選択ダイアログに選択時の通知先をセット
        if (seedSelectDialog != null)
        {
            seedSelectDialog.Setup(OnSelectCropFromDialog);
        }

        RefreshUI();
    }

    private void OnEnable()
    {
        // PlayerDataManager の所持金変動イベントを購読
        if (PlayerDataManager.Instance != null)
        {
            PlayerDataManager.Instance.OnGoldChanged += UpdateGoldUI;
            UpdateGoldUI(PlayerDataManager.Instance.CurrentGold);
        }

        RefreshUI();
    }

    private void OnDisable()
    {
        // イベントの購読解除
        if (PlayerDataManager.Instance != null)
        {
            PlayerDataManager.Instance.OnGoldChanged -= UpdateGoldUI;
        }
    }

    public void RefreshUI()
    {
        // 所持金は PlayerDataManager から取得
        int currentGold = PlayerDataManager.Instance != null ? PlayerDataManager.Instance.CurrentGold : 0;
        if (goldText != null) goldText.text = $"所持金\n {currentGold:N0} G";

        if (unlockPotButton != null)
        {
            bool canUnlockMore = (unlockedPotCount < potSlots.Count);
            unlockPotButton.gameObject.SetActive(canUnlockMore);
            if (canUnlockMore)
            {
                unlockPotButton.interactable = (currentGold >= unlockCost);
                if (unlockCostText != null) unlockCostText.text = $"鉢を増やす ({unlockCost}G)";
            }
        }

        int seedCount = (selectedCrop != null && selectedCrop.seedItem != null && inventoryManager != null)
            ? inventoryManager.GetItemCount(selectedCrop.seedItem)
            : 0;

        if (seedCount <= 0)
        {
            selectedCrop = null;
        }

        if (selectedCrop != null)
        {
            if (selectedCropText != null) selectedCropText.text = $"{selectedCrop.cropName} (所持:{seedCount})";
            if (selectedSeedIconImage != null && selectedCrop.seedItem != null)
            {
                selectedSeedIconImage.sprite = selectedCrop.seedItem.icon;
                selectedSeedIconImage.enabled = true;
            }
        }
        else
        {
            if (selectedCropText != null) selectedCropText.text = "種を選択してください";
            if (selectedSeedIconImage != null) selectedSeedIconImage.enabled = false;
        }

        if (plantButton != null)
        {
            plantButton.interactable = (selectedCrop != null && seedCount > 0 && HasEmptyPot());
        }
    }

    /// <summary>
    /// ポップアップ内で種が選択された時
    /// </summary>
    private void OnSelectCropFromDialog(CropData crop)
    {
        selectedCrop = crop;

        SoundManager.Instance.PlaySE(SoundType.SeType.Click);

        RefreshUI();
    }

    /// <summary>
    /// 「植える」ボタンを押した時
    /// </summary>
    public void OnClickPlant()
    {
        if (selectedCrop == null || selectedCrop.seedItem == null || inventoryManager == null) return;

        if (inventoryManager.ConsumeItem(selectedCrop.seedItem, 1))
        {
            foreach (var pot in potSlots)
            {
                if (pot.CurrentState == PotState.Empty)
                {
                    pot.PlantCrop(selectedCrop);
                    Debug.Log($"[{pot.PotIndex + 1}番目の鉢] に {selectedCrop.cropName} を植えました。");

                    SoundManager.Instance.PlaySE(SoundType.SeType.Give);

                    break;
                }
            }
        }

        RefreshUI();
    }

    private void OnHarvestPot(int potIndex)
    {
        if (potIndex < 0 || potIndex >= potSlots.Count) return;

        CropData harvestedCrop = potSlots[potIndex].HarvestAndClear();

        if (harvestedCrop != null && harvestedCrop.harvestItem != null)
        {
            inventoryManager.AddItem(harvestedCrop.harvestItem, harvestedCrop.harvestAmount);
            Debug.Log($"[{harvestedCrop.harvestItem.itemName}] を {harvestedCrop.harvestAmount}個 収穫しました！");

            SoundManager.Instance.PlaySE(SoundType.SeType.Get);
        }

        RefreshUI();
    }

    public void OnClickUnlockPot()
    {
        if (unlockedPotCount >= potSlots.Count || PlayerDataManager.Instance == null) return;

        // PlayerDataManager の ConsumeGold を使ってコストを支払う
        if (PlayerDataManager.Instance.ConsumeGold(unlockCost))
        {
            potSlots[unlockedPotCount].UnlockPot();
            unlockedPotCount++;
            unlockCost = Mathf.RoundToInt(unlockCost * 1.5f);

            SoundManager.Instance.PlaySE(SoundType.SeType.Upgrade);

            RefreshUI();
        }
    }

    // PlayerDataManager のイベントから呼ばれる所持金UI更新メソッド
    private void UpdateGoldUI(int gold)
    {
        if (goldText != null)
        {
            goldText.text = $"所持金: {gold:N0} G";
        }
        RefreshUI(); // 所持金変動に伴い、鉢解放ボタンの活性・非活性も再チェック
    }

    private bool HasEmptyPot()
    {
        foreach (var pot in potSlots)
        {
            if (pot.CurrentState == PotState.Empty) return true;
        }
        return false;
    }
}