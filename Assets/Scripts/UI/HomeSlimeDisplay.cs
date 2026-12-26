using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HomeSlimeDisplay : MonoBehaviour
{
    [Header("スライムデータ参照")]
    [SerializeField] private SlimeStatus playerSlimeStatus;

    [Header("UI参照")]
    [SerializeField] private Image slimeImage;              // 表示するスライムのImage

    private void Start()
    {
        UpdateSlimeDisplay();
    }

    private void OnEnable()
    {
        // 図鑑パネルなどを閉じてホーム画面に戻った際にも最新状態に更新する
        UpdateSlimeDisplay();
    }

    /// <summary>
    /// 選択中のスライムの画像と名前をホーム画面のUIに反映する
    /// </summary>
    public void UpdateSlimeDisplay()
    {
        // 1. 図鑑画面で選んだスライムがあればそれを優先、なければ SlimeStatus の currentForm を使う
        SlimeForm activeForm = null;

        if (BattleDataSender.SelectedSlimeForm != null)
        {
            activeForm = BattleDataSender.SelectedSlimeForm;
        }
        else if (playerSlimeStatus != null)
        {
            activeForm = playerSlimeStatus.currentForm;
        }

        // 2. 画像の反映
        if (slimeImage != null)
        {
            if (activeForm != null && activeForm.formSprite != null)
            {
                slimeImage.sprite = activeForm.formSprite;
                slimeImage.enabled = true;
            }
            else
            {
                slimeImage.enabled = false;
            }
        }
    }
}
