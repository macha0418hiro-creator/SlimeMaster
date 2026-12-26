using UnityEngine;

public enum ItemType
{
    Adaptation, // 適応度アップアイテム
    Consumable, // 回復アイテムなど
    Material,   // 換金・素材など
    Seed,       // 種
    Other,      //その他
}

[CreateAssetMenu(fileName = "NewItem", menuName = "Slime/Item Data")]
public class ItemData : ScriptableObject
{
    [Header("基本情報")]
    public string itemId;
    public string itemName;
    public Sprite icon;
    [TextArea] public string description;
    public ItemType itemType = ItemType.Adaptation;

    [Header("ショップ用設定")]
    public int buyPrice = 100;   // 買い値（ショップでの販売価格）
    public int sellPrice = 50;   // 売り値（プレイヤーからの買取価格）

    [Header("適応効果（ItemTypeがAdaptationの場合）")]
    public ElementType targetElement;   // Poison, Fire, Water
    public int addAdaptationValue = 10; // 増加するポイント
    public int thresholdValue = 100;    // 達成目標値
    public SlimeForm nextForm;          // 条件達成時の進化先形態
}