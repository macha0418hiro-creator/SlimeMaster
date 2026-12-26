using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewSlimeForm", menuName = "Slime/Slime Form")]
public class SlimeForm : ScriptableObject
{
    public string formId;                // 形態の一意のID（例: "fire_slime_01"）
    public string formName;              // 形態名
    public Sprite formSprite;            // 見た目（スプライト）
    public Sprite damageSprite;          // 攻撃を食らった時用
    public Sprite resistSprite;          // 得意属性の攻撃を食らった時用
    public Sprite weakSprite;            // 苦手属性の攻撃を食らった時用
    public ElementType element;          // 自身の属性

    [Header("属性の相性設定")]
    public ElementType resistElement;    // 得意属性（この属性の攻撃を受けるとダメージ半減 x0.5）
    public ElementType weakElement;      // 苦手属性（この属性の攻撃を受けるとダメージ倍増 x2.0）

    [Header("図鑑テキスト")]
    [TextArea(3, 6)]
    public string description;

    [Header("基礎ステータス（レベル1の時の基準値）")]
    public int baseHp = 100;
    public int baseAttack = 15;
    public int baseDefense = 10;

    [Header("ステータス成長係数（レベルアップごとの上昇量）")]
    public float hpGrowthPerLevel = 10f;
    public float attackGrowthPerLevel = 3f;
    public float defenseGrowthPerLevel = 2f;

    [Header("使用可能スキル")]
    public List<SkillData> skillList;  // その形態で使える技リスト

    [Header("バトル勝利時の報酬設定")]
    public int rewardGold = 100;              // 獲得ゴールド
    public ItemData rewardItem;             // 獲得アイテム
    public int minRewardItemCount = 1;      // 獲得個数の最小値
    public int maxRewardItemCount = 3;      // 獲得個数の最大値

    /// <summary>
    /// 現在のレベルに応じた実際のステータスを計算して返す
    /// </summary>
    public int CalculateHp(int level)
    {
        return Mathf.RoundToInt(baseHp + (level - 1) * hpGrowthPerLevel);
    }

    public int CalculateAttack(int level)
    {
        return Mathf.RoundToInt(baseAttack + (level - 1) * attackGrowthPerLevel);
    }

    public int CalculateDefense(int level)
    {
        return Mathf.RoundToInt(baseDefense + (level - 1) * defenseGrowthPerLevel);
    }
}