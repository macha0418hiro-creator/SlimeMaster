using UnityEngine;

[CreateAssetMenu(fileName = "NewCropData", menuName = "ScriptableObjects/CropData")]
public class CropData : ScriptableObject
{
    public string cropName = "毒草の種";
    public ItemData seedItem;        // インベントリで管理する「種アイテム」のデータ
    public Sprite seedIcon;          // 種のアイコン（UI選択用）
    public Sprite growingSprite;     // 成長中の画像
    public Sprite harvestSprite;     // 収穫可能時の画像
    public ItemData harvestItem;     // 収穫時に手に入るアイテム（毒草など）
    public int harvestAmount = 1;    // 収穫数
    public float growTimeSeconds = 30f; // 収穫までにかかる時間（秒）
}