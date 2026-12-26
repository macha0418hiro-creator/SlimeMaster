using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BattleUI : MonoBehaviour
{
    [Header("プレイヤーUI")]
    [SerializeField] private TextMeshProUGUI playerNameText;
    [SerializeField] private Slider playerHpSlider;
    [SerializeField] private Image playerImage;

    [Header("敵UI")]
    [SerializeField] private TextMeshProUGUI enemyNameText;
    [SerializeField] private Slider enemyHpSlider;
    [SerializeField] private Image enemyImage;

    [Header("バトルログUI")]
    [SerializeField] private TextMeshProUGUI logText;

    [Header("コマンドボタンUI")]
    [SerializeField] private Button attack1Button;
    [SerializeField] private TextMeshProUGUI attack1CtText;
    [SerializeField] private Button attack2Button;
    [SerializeField] private TextMeshProUGUI attack2CtText;
    [SerializeField] private Button guardButton;

    [Header("リザルトUI（敗北用）")]
    [SerializeField] private GameObject losePanel;                // 敗北時の薄いパネル＆ボタン全体

    [Header("リザルトUI（勝利用）")]
    [SerializeField] private GameObject winPanel;                 // 勝利時の薄いパネル＆ボタン全体
    [SerializeField] private TextMeshProUGUI rewardGoldText;      // 獲得ゴールド表示用
    [SerializeField] private Image rewardItemIconImage;           // 獲得アイテムアイコン用
    [SerializeField] private TextMeshProUGUI rewardItemCountText; // 獲得アイテム個数用

    private void Awake()
    {
        // 起動時はリザルトパネルを両方非表示にしておく
        if (losePanel != null) losePanel.SetActive(false);
        if (winPanel != null) winPanel.SetActive(false);
    }

    /// <summary>
    /// プレイヤーの表示を更新
    /// </summary>
    public void UpdatePlayerUI(string name, int currentHp, int maxHp, Sprite playerSprite = null)
    {
        if (playerNameText != null)
        {
            playerNameText.text = $"{name} \nHP: {currentHp}/{maxHp}";
        }

        if (playerHpSlider != null)
        {
            playerHpSlider.maxValue = maxHp;
            playerHpSlider.value = currentHp;
        }

        if (playerImage != null)
        {
            if (playerSprite != null)
            {
                playerImage.gameObject.SetActive(true);
                playerImage.sprite = playerSprite;
            }
            else
            {
                playerImage.gameObject.SetActive(false);
            }
        }
    }

    /// <summary>
    /// 敵の表示を更新
    /// </summary>
    public void UpdateEnemyUI(string name, int currentHp, int maxHp, Sprite enemySprite = null)
    {
        if (enemyNameText != null)
        {
            enemyNameText.text = $"{name} \nHP: {currentHp}/{maxHp}";
        }

        if (enemyHpSlider != null)
        {
            enemyHpSlider.maxValue = maxHp;
            enemyHpSlider.value = currentHp;
        }

        if (enemyImage != null)
        {
            if (enemySprite != null)
            {
                enemyImage.gameObject.SetActive(true);
                enemyImage.sprite = enemySprite;
            }
            else
            {
                enemyImage.gameObject.SetActive(false);
            }
        }
    }

    /// <summary>
    /// メッセージログを表示
    /// </summary>
    public void SetLog(string message)
    {
        if (logText != null)
        {
            logText.text = message;
        }
    }

    /// <summary>
    /// スキルボタンのCT状態（押せるか・残りターン数）を更新する
    /// </summary>
    public void UpdateSkillButtonState(int attack1Ct, int attack2Ct, bool isPlayerTurn)
    {
        // Attack1のボタン制御
        if (attack1Button != null)
        {
            bool canUse1 = (attack1Ct <= 0) && isPlayerTurn;
            attack1Button.interactable = canUse1;

            if (attack1CtText != null)
            {
                attack1CtText.text = attack1Ct > 0 ? $"CT:{attack1Ct}" : "";
            }
        }

        // Attack2のボタン制御
        if (attack2Button != null)
        {
            bool canUse2 = (attack2Ct <= 0) && isPlayerTurn;
            attack2Button.interactable = canUse2;

            if (attack2CtText != null)
            {
                attack2CtText.text = attack2Ct > 0 ? $"CT:{attack2Ct}" : "";
            }
        }

        // ガードボタン制御（プレイヤーのターンのみ押せる）
        if (guardButton != null)
        {
            guardButton.interactable = isPlayerTurn;
        }
    }

    /// <summary>
    /// 敗北時のリザルトUIを表示
    /// </summary>
    public void ShowLoseResult()
    {
        if (losePanel != null) losePanel.SetActive(true);
    }

    /// <summary>
    /// 勝利時のリザルトUIを表示（報酬情報をセット）
    /// </summary>
    public void ShowWinResult(int gold, ItemData rewardItem, int itemCount)
    {
        if (winPanel != null) winPanel.SetActive(true);

        if (rewardGoldText != null)
        {
            rewardGoldText.text = $"獲得ゴールド: {gold:N0} G";
        }

        if (rewardItemIconImage != null)
        {
            if (rewardItem != null && rewardItem.icon != null)
            {
                rewardItemIconImage.sprite = rewardItem.icon;
                rewardItemIconImage.enabled = true;
            }
            else
            {
                rewardItemIconImage.enabled = false;
            }
        }

        if (rewardItemCountText != null)
        {
            rewardItemCountText.text = rewardItem != null ? $"{itemCount}個" : "";
        }
    }
}