using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SlimeBookSlot : MonoBehaviour
{
    [Header("UI参照")]
    [SerializeField] private Image iconImage;          // スライムのアイコン
    [SerializeField] private TextMeshProUGUI idText;   // 図鑑番号テキスト
    [SerializeField] private GameObject lockOverlay;   // 未開放時のマスクや「???」用パネル
    [SerializeField] private Button slotButton;        // 選択用ボタン

    private SlimeForm slimeData;
    private bool isUnlocked;
    private System.Action<SlimeForm, bool> onSelectedCallback;

    /// <summary>
    /// スロットの初期化
    /// </summary>
    public void Setup(SlimeForm data, bool unlocked, System.Action<SlimeForm, bool> onSelected)
    {
        slimeData = data;
        isUnlocked = unlocked;
        onSelectedCallback = onSelected;

        if (idText != null)
        {
            idText.text = $"No.{slimeData.formId}";
        }

        if (isUnlocked)
        {
            // 解放済み：本来のアイコンを表示
            if (iconImage != null)
            {
                iconImage.gameObject.SetActive(true);
                iconImage.sprite = slimeData.formSprite;
                iconImage.color = Color.white;
            }
            if (lockOverlay != null) lockOverlay.SetActive(false);
        }
        else
        {
            // 未解放：シルエット（黒塗り）またはアイコン非表示＆「???」
            if (iconImage != null)
            {
                iconImage.sprite = slimeData.formSprite;
                iconImage.color = Color.black; // シルエット風にする場合
            }
            if (lockOverlay != null) lockOverlay.SetActive(true);
        }

        if (slotButton != null)
        {
            slotButton.onClick.RemoveAllListeners();
            slotButton.onClick.AddListener(() => onSelectedCallback?.Invoke(slimeData, isUnlocked));
        }
    }
}