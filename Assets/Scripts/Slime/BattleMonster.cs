using JetBrains.Annotations;
using UnityEngine;

public class BattleMonster : MonoBehaviour
{
    [Header("スライムの形態データ")]
    [SerializeField] private SlimeForm currentForm;

    // 戦闘中の実数値
    public string MonsterName { get; private set; }
    public ElementType Element { get; private set; }
    public ElementType ResistElement { get; private set; } // 得意属性
    public ElementType WeakElement { get; private set; }   // 苦手属性
    public int MaxHp { get; private set; }
    public int Attack { get; private set; }
    public int Defense { get; private set; }
    public int CurrentHp { get; private set; }

    // 戦闘中の見た目用スプライト（SlimeForm アセット自体は書き換えない）
    public Sprite CurrentDisplaySprite { get; private set; }
    private Sprite normalSprite;

    // ガード中かどうか
    public bool IsGuarding { get; set; } = false;

    // クールタイム管理用
    private int attack1CoolTime = 0;
    private int attack2CoolTime = 0;

    public int Attack1CoolTime => attack1CoolTime;
    public int Attack2CoolTime => attack2CoolTime;
    public SlimeForm CurrentForm => currentForm;

    /// <summary>
    /// 戦闘開始時に SlimeForm とレベルからステータスを計算して読み込む
    /// </summary>
    public void SetupFromForm(SlimeForm form, int level = 1)
    {
        currentForm = form;
        MonsterName = form.formName;
        Element = form.element;
        ResistElement = form.resistElement;
        WeakElement = form.weakElement;

        // 通常時のスプライトと初期表示スプライトをセットする
        normalSprite = form.damageSprite;
        CurrentDisplaySprite = normalSprite;

        MaxHp = form.CalculateHp(level);
        Attack = form.CalculateAttack(level);
        Defense = form.CalculateDefense(level);

        CurrentHp = MaxHp;
        IsGuarding = false;

        attack1CoolTime = 0;
        attack2CoolTime = 0;
    }

    public void OnTurnStart()
    {
        IsGuarding = false;
        CurrentDisplaySprite = normalSprite; // ターン開始時に通常表情へ戻す

        if (attack1CoolTime > 0) attack1CoolTime--;
        if (attack2CoolTime > 0) attack2CoolTime--;
    }

    public bool CanUseSkill(int index)
    {
        if (index == 0) return attack1CoolTime <= 0;
        if (index == 1) return attack2CoolTime <= 0;
        return true;
    }

    public void SetCoolTime(int index, SkillData skill)
    {
        if (skill == null) return;
        if (index == 0) attack1CoolTime = skill.coolTime;
        if (index == 1) attack2CoolTime = skill.coolTime;
    }

    public SkillData GetSkill(int index)
    {
        if (currentForm != null && currentForm.skillList != null && currentForm.skillList.Count > index)
        {
            return currentForm.skillList[index];
        }
        return null;
    }

    /// <summary>
    /// 属性相性、スキル威力、ガード状態を考慮したダメージ計算処理
    /// </summary>
    public void TakeSkillDamage(BattleMonster attacker, SkillData skill)
    {
        int skillPower = skill != null ? skill.power : 0;
        int rawDamage = (attacker.Attack + skillPower) - Defense;
        if (rawDamage < 1) rawDamage = 1;

        // --- 属性判定 ---
        // 技に属性設定がある場合はその属性、なければ攻撃者の属性を使用
        ElementType attackElement = (skill != null) ? skill.element : attacker.Element;
        float elementMultiplier = 1.0f;

        SoundType.SeType seType = SoundType.SeType.HitNomal;

        if (attackElement == ResistElement)
        {
            elementMultiplier = 0.5f; // 得意属性：ダメージ半減
            CurrentDisplaySprite = currentForm != null && currentForm.resistSprite != null
                ? currentForm.resistSprite
                : normalSprite;
            Debug.Log($"{MonsterName} は得意な属性攻撃のためダメージを半減（x0.5）！");

            seType = SoundType.SeType.HitResist;
        }
        else if (attackElement == WeakElement || attackElement == ElementType.God || Element == ElementType.God)
        {
            elementMultiplier = 2.0f; // 苦手属性：ダメージ倍増
            CurrentDisplaySprite = currentForm != null && currentForm.weakSprite != null
                ? currentForm.weakSprite
                : normalSprite;
            Debug.Log($"{MonsterName} は苦手な属性攻撃を受け、大ダメージ（x2.0）！");

            seType = SoundType.SeType.HitWeak;
        }
        else
        {
            CurrentDisplaySprite = normalSprite;
        }

        // 属性倍率を適用
        int calculatedDamage = Mathf.RoundToInt(rawDamage * elementMultiplier);
        if (calculatedDamage < 1) calculatedDamage = 1;

        // ガード中軽減
        if (IsGuarding)
        {
            calculatedDamage = Mathf.Max(1, calculatedDamage / 2);
            Debug.Log($"{MonsterName} はガードでダメージを軽減した！");
        }

        CurrentHp -= calculatedDamage;
        if (CurrentHp < 0) CurrentHp = 0;

        string skillName = skill != null ? skill.skillName : "通常攻撃";
        Debug.Log($"{MonsterName} は {skillName} による {calculatedDamage} のダメージを受けた！（残HP: {CurrentHp}/{MaxHp}）");

        SoundManager.Instance.PlaySE(seType);
    }
}