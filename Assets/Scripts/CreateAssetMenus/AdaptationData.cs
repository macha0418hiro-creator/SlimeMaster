using UnityEngine;

[CreateAssetMenu(fileName = "NewAdaptation", menuName = "Slime/Adaptation Data")]
public class AdaptationData : ScriptableObject
{
    public string itemId;              // 対象アイテムのID（例: "fire_ruby"）
    public ElementType targetElement;  // 適応する属性
    public int addAdaptationValue = 10; // 1回の使用で増える適応ポイント
    public int thresholdValue = 100;   // 進化に必要な目標値
    public SlimeForm nextForm;         // 目標到達時に解放・進化する形態
}