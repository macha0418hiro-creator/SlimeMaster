using UnityEngine;

[CreateAssetMenu(fileName = "NewSkillData", menuName = "Slime/Skill Data")]
public class SkillData : ScriptableObject
{
    [Header("基本情報")]
    public string skillName = "たい当たり";
    [TextArea] public string description = "敵に通常ダメージを与える。";

    [Header("性能")]
    public ElementType element = ElementType.None;  // 技の属性
    public int power = 20;                          // 威力

    [Header("ターン制限")]
    public int coolTime = 0;
}