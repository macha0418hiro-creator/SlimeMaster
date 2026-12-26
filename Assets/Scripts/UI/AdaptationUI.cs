using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AdaptationUI : MonoBehaviour
{
    [System.Serializable]
    public struct ElementBarUI
    {
        public ElementType elementType;
        public Image barImage;
    }

    [Header("データ参照")]
    [SerializeField] private SlimeStatus playerStatus;
    [SerializeField] private InventoryManager inventoryManager;
    [SerializeField] private EvolutionManager evolutionManager;
    [SerializeField] private SlimeForm normalForm;
    [SerializeField] private SlimeForm failureForm;

    [Header("特殊進化設定（全属性15以上）")]
    [SerializeField] private int allElementsThreshold = 15;
    [SerializeField] private SlimeForm allElementsEvolutionForm;

    [Header("上限設定")]
    [SerializeField] private int maxTotalAdaptation = 100;

    [Header("ポップアップパネル")]
    [SerializeField] private GameObject itemSelectPanel;

    [Header("スライム基本情報")]
    [SerializeField] private Image slimeImage;
    [SerializeField] private TextMeshProUGUI slimeNameText;

    [Header("積み上げ式ゲージ（属性バーのリスト）")]
    [SerializeField] private List<ElementBarUI> elementBars = new List<ElementBarUI>();
    [SerializeField] private TextMeshProUGUI adaptationText;

    [Header("ボタン群")]
    [SerializeField] private Button evolveOrResetButton;
    [SerializeField] private TextMeshProUGUI evolveOrResetText;

    [SerializeField] private Button giveItemButton;
    [SerializeField] private Button selectItemButton;
    [SerializeField] private Image selectedItemIconImage;

    private ItemData currentlySelectedItem;

    private void OnEnable()
    {
        RefreshUI();
    }

    public void RefreshUI()
    {
        if (playerStatus == null || playerStatus.currentForm == null) return;

        SlimeForm currentForm = playerStatus.currentForm;
        bool isNormal = (currentForm == normalForm);

        if (slimeImage != null) slimeImage.sprite = currentForm.formSprite;
        if (slimeNameText != null) slimeNameText.text = currentForm.formName;

        UpdateStackedGauge();

        int itemCount = (currentlySelectedItem != null && inventoryManager != null)
            ? inventoryManager.GetItemCount(currentlySelectedItem)
            : 0;

        int totalAdaptation = playerStatus.GetTotalAdaptation();

        if (isNormal)
        {
            if (evolveOrResetText != null) evolveOrResetText.text = "進化";
            if (evolveOrResetButton != null) evolveOrResetButton.interactable = (totalAdaptation >= maxTotalAdaptation);

            if (giveItemButton != null)
                giveItemButton.interactable = (currentlySelectedItem != null && itemCount > 0 && totalAdaptation < maxTotalAdaptation);
            if (selectItemButton != null) selectItemButton.interactable = true;
        }
        else
        {
            if (evolveOrResetText != null) evolveOrResetText.text = "リセット";
            if (evolveOrResetButton != null) evolveOrResetButton.interactable = true;

            if (giveItemButton != null) giveItemButton.interactable = false;
            if (selectItemButton != null) selectItemButton.interactable = false;
        }

        if (selectedItemIconImage != null)
        {
            if (currentlySelectedItem != null && currentlySelectedItem.icon != null && itemCount > 0)
            {
                selectedItemIconImage.sprite = currentlySelectedItem.icon;
                selectedItemIconImage.enabled = true;
            }
            else
            {
                selectedItemIconImage.enabled = false;
                currentlySelectedItem = null;
            }
        }
    }

    private void UpdateStackedGauge()
    {
        float currentOffsetRatio = 0f;
        string textSummary = "";

        foreach (var barUI in elementBars)
        {
            if (barUI.barImage == null) continue;

            int val = playerStatus.GetAdaptation(barUI.elementType);
            float rawRatio = Mathf.Max(0f, (float)val / maxTotalAdaptation);

            // 合計1.0（100%）を超えないように残枠でクリップ
            float remainingRatio = Mathf.Max(0f, 1f - currentOffsetRatio);
            float drawRatio = Mathf.Min(rawRatio, remainingRatio);

            barUI.barImage.fillAmount = drawRatio;
            SetBarOffset(barUI.barImage, currentOffsetRatio);

            currentOffsetRatio += drawRatio;
            textSummary += $"{GetElementNameText(barUI.elementType)}:{val}%  ";
        }

        if (adaptationText != null)
        {
            adaptationText.text = textSummary.TrimEnd();
        }
    }

    private void SetBarOffset(Image barImage, float startRatio)
    {
        RectTransform rect = barImage.rectTransform;
        RectTransform parentRect = rect.parent as RectTransform;

        if (parentRect != null)
        {
            float parentWidth = parentRect.rect.width;
            Vector2 pos = rect.anchoredPosition;
            pos.x = parentWidth * startRatio;
            rect.anchoredPosition = pos;
        }
    }

    public void OnClickEvolveOrReset()
    {
        bool isNormal = (playerStatus.currentForm == normalForm);

        if (isNormal)
        {
            EvaluateAndEvolve();
        }
        else
        {
            playerStatus.currentForm = normalForm;
            playerStatus.ResetAdaptations();
            Debug.Log("ノーマルスライムにリセットしました。");

            SoundManager.Instance?.PlaySE(SoundType.SeType.Click);
        }

        RefreshUI();
    }

    private void EvaluateAndEvolve()
    {
        bool all15 = AreAllElementsAtLeast(allElementsThreshold);
        Debug.Log($"[EvoCheck] all15={all15}, threshold={allElementsThreshold}, specialForm={(allElementsEvolutionForm != null ? allElementsEvolutionForm.formName : "NULL")}");

        // 1. 全6属性が基準値（15）以上なら特殊進化を最優先
        if (all15 && allElementsEvolutionForm != null)
        {
            playerStatus.currentForm = allElementsEvolutionForm;
            SlimeBookUnlockManager.UnlockSlime(allElementsEvolutionForm.formId);
            Debug.Log($"特殊進化！[{allElementsEvolutionForm.formName}] に進化！");
            SoundManager.Instance?.PlaySE(SoundType.SeType.Success);
            RefreshUI();
            return;
        }

        // 2. 通常の基準値達成アイテムで進化
        ItemData matchedItem = FindEligibleEvolutionItem();
        if (matchedItem != null && matchedItem.nextForm != null)
        {
            playerStatus.currentForm = matchedItem.nextForm;
            SlimeBookUnlockManager.UnlockSlime(matchedItem.nextForm.formId);
            Debug.Log($"適応成功！[{matchedItem.nextForm.formName}] に進化！");
            SoundManager.Instance?.PlaySE(SoundType.SeType.Success);
            RefreshUI();
            return;
        }

        // 3. どちらにも当てはまらない場合のみ失敗フォーム（トラッシュスライム）
        if (failureForm != null)
        {
            playerStatus.currentForm = failureForm;
            Debug.Log($"適応失敗... [{failureForm.formName}] になりました。");
            SoundManager.Instance?.PlaySE(SoundType.SeType.Failure);
        }

        RefreshUI();
    }


    private bool AreAllElementsAtLeast(int requiredValue)
    {
        ElementType[] targetElements =
        {
            ElementType.Poison,
            ElementType.Fire,
            ElementType.Water,
            ElementType.Rock,
            ElementType.Mushroom,
            ElementType.Ice
    };

        foreach (var elem in targetElements)
        {
            if (playerStatus.GetAdaptation(elem) < requiredValue)
                return false;
        }
        return true;
    }


    private ItemData FindEligibleEvolutionItem()
    {
        List<ItemData> history = playerStatus.GetUsedItemHistory();

        for (int i = history.Count - 1; i >= 0; i--)
        {
            ItemData item = history[i];
            if (item == null || item.itemType != ItemType.Adaptation) continue;

            int currentVal = playerStatus.GetAdaptation(item.targetElement);
            if (currentVal >= item.thresholdValue)
            {
                return item;
            }
        }

        return null;
    }

    public void OnClickGiveItem()
    {
        if (currentlySelectedItem == null || inventoryManager == null || playerStatus == null) return;

        int currentTotal = playerStatus.GetTotalAdaptation();
        int remaining = Mathf.Max(0, maxTotalAdaptation - currentTotal);
        if (remaining <= 0)
        {
            Debug.Log("適応度の合計上限（100%）に達しています。");
            RefreshUI();
            return;
        }

        SoundManager.Instance?.PlaySE(SoundType.SeType.Give);

        if (inventoryManager.ConsumeItem(currentlySelectedItem, 1))
        {
            int actualAdd = Mathf.Min(currentlySelectedItem.addAdaptationValue, remaining);
            playerStatus.AddAdaptation(currentlySelectedItem.targetElement, actualAdd);
            Debug.Log($"{currentlySelectedItem.itemName} を与えました（+{actualAdd}% / 合計: {playerStatus.GetTotalAdaptation()}/{maxTotalAdaptation}）");
        }

        RefreshUI();
    }

    public void OnClickOpenItemList()
    {
        if (itemSelectPanel != null)
        {
            itemSelectPanel.SetActive(true);
        }
    }

    public void SetSelectedItem(ItemData item)
    {
        currentlySelectedItem = item;

        if (itemSelectPanel != null)
        {
            itemSelectPanel.SetActive(false);
            SoundManager.Instance?.PlaySE(SoundType.SeType.Click);
        }

        RefreshUI();
    }

    private string GetElementNameText(ElementType type)
    {
        switch (type)
        {
            case ElementType.Poison: return "毒";
            case ElementType.Fire: return "\n火";
            case ElementType.Water: return "\n水";
            case ElementType.Rock: return "\n岩";
            case ElementType.Mushroom: return "\nキノコ";
            case ElementType.Ice: return "\n氷";
            default: return type.ToString();
        }
    }
}
