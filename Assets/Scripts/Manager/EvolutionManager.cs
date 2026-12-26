using System;
using UnityEngine;

public class EvolutionManager : MonoBehaviour
{
    [Header("ステータス参照")]
    [SerializeField] private SlimeStatus playerStatus;

    [Header("適応度の合計上限設定")]
    [SerializeField] private int maxTotalAdaptation = 100;

    [Header("特殊進化設定（全属性15以上）")]
    [SerializeField] private int allElementsThreshold = 15;
    [SerializeField] private SlimeForm allElementsEvolutionForm;

    [Header("適応失敗時の解放ID")]
    [SerializeField] private string failUnlockSlimeId = "053";

    /// <summary>
    /// ItemData からデータを受け取って合計上限内に収まるよう適応度を加算し、進化判定を行う
    /// </summary>
    public SlimeForm ProcessItemAdaptation(ItemData item)
    {
        if (playerStatus == null)
            return null;

        if (item == null || item.itemType != ItemType.Adaptation)
            return playerStatus.currentForm;

        // 1. 合計上限を超えないように実際の加算量を算出
        int currentTotal = playerStatus.GetTotalAdaptation();
        int remainingTotalCapacity = Mathf.Max(0, maxTotalAdaptation - currentTotal);
        int actualAddValue = Mathf.Min(item.addAdaptationValue, remainingTotalCapacity);

        if (actualAddValue > 0)
        {
            playerStatus.AddAdaptation(item.targetElement, actualAddValue);
        }
        else
        {
            Debug.Log("適応度の合計上限に達しているため、これ以上加算できません。");
        }

        int currentVal = playerStatus.GetAdaptation(item.targetElement);
        Debug.Log($"[{item.targetElement}] の適応度が +{actualAddValue}（要求: +{item.addAdaptationValue}）上昇！（現在: {currentVal} / 基準値: {item.thresholdValue} / 合計: {playerStatus.GetTotalAdaptation()}/{maxTotalAdaptation}）");

        // 2. 6種類の属性がすべて15%以上かチェック（特殊進化）
        if (AreAllElementsAtLeast(allElementsThreshold) && allElementsEvolutionForm != null)
        {
            Debug.Log($"特殊進化！全属性が {allElementsThreshold}% 以上のため、[{allElementsEvolutionForm.formName}] へ進化します。");
            SlimeBookUnlockManager.UnlockSlime(allElementsEvolutionForm.formId);
            return allElementsEvolutionForm;
        }

        // 3. 通常の基準値（thresholdValue）チェック
        if (currentVal >= item.thresholdValue && item.nextForm != null)
        {
            Debug.Log($"適応成功！ [{item.targetElement}] の基準値を達成し、[{item.nextForm.formName}] へ進化します。");
            SlimeBookUnlockManager.UnlockSlime(item.nextForm.formId);
            return item.nextForm;
        }

        // 4. 合計が上限に達しているのに基準を満たしていない場合 ➔ 適応失敗判定
        if (IsTotalMaxReached() && currentVal < item.thresholdValue)
        {
            Debug.Log("適応失敗：上限に達しましたが、基準値を満たす属性がありませんでした。");
            if (!string.IsNullOrEmpty(failUnlockSlimeId))
            {
                SlimeBookUnlockManager.UnlockSlime(failUnlockSlimeId);
            }
        }

        return playerStatus.currentForm;
    }

    /// <summary>
    /// 6種類の属性がすべて指定値以上か判定する
    /// </summary>
    private bool AreAllElementsAtLeast(int requiredValue)
    {
        int checkedCount = 0;

        foreach (ElementType element in Enum.GetValues(typeof(ElementType)))
        {
            if (element.ToString() == "None")
                continue;

            checkedCount++;
            if (playerStatus.GetAdaptation(element) < requiredValue)
            {
                return false;
            }
        }

        return checkedCount == 6;
    }

    private bool IsTotalMaxReached()
    {
        return playerStatus.GetTotalAdaptation() >= maxTotalAdaptation;
    }
}
