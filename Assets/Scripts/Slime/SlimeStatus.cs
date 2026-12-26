using System.Collections.Generic;
using UnityEngine;

public class SlimeStatus : MonoBehaviour
{
    public SlimeForm currentForm;

    // 各属性の数値を保持する辞書
    private Dictionary<ElementType, int> adaptationValues = new Dictionary<ElementType, int>();

    // 使用された適応アイテムの履歴
    private List<ItemData> usedItemHistory = new List<ItemData>();

    public int GetAdaptation(ElementType type)
    {
        return adaptationValues.TryGetValue(type, out int val) ? val : 0;
    }

    /// <summary>
    /// 属性と加算量を指定して適応度を加算する（合計上限・0未満防止は呼び出し側またはここで制御）
    /// </summary>
    public void AddAdaptation(ElementType type, int amount)
    {
        if (amount <= 0) return;

        int current = GetAdaptation(type);
        adaptationValues[type] = Mathf.Max(0, current + amount);
    }

    public void AddAdaptation(ItemData item)
    {
        if (item == null || item.itemType != ItemType.Adaptation) return;

        // 属性値の加算（既存互換のため 0〜100 の範囲に収める）
        int current = GetAdaptation(item.targetElement);
        int clampedAdd = Mathf.Clamp(item.addAdaptationValue, 0, Mathf.Max(0, 100 - current));
        AddAdaptation(item.targetElement, clampedAdd);

        // 使用履歴に追加
        usedItemHistory.Add(item);
    }

    public List<ItemData> GetUsedItemHistory()
    {
        return usedItemHistory;
    }

    public int GetTotalAdaptation()
    {
        int total = 0;
        foreach (var pair in adaptationValues)
        {
            total += pair.Value;
        }
        return total;
    }

    public void ResetAdaptations()
    {
        adaptationValues.Clear();
        usedItemHistory.Clear();
    }
}
