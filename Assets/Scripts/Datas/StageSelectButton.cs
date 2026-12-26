using UnityEngine;
using UnityEngine.UI;
using TMPro; 

public class StageSelectButton : MonoBehaviour
{
    [Header("ステージ設定")]
    [SerializeField] private SlimeForm enemyForm;  // このステージの敵データ
    [SerializeField] private int enemyLevel = 1;   // このステージの敵レベル

    [Header("システム参照")]
    [SerializeField] private StageSelectManager stageSelectManager; // ステージマネージャー

    [Header("UI")]
    public Image Icon;
    public TextMeshProUGUI clearedText;

    private void Start()
    {
        // 参照が未設定ならシーン内から自動取得
        if (stageSelectManager == null)
        {
            stageSelectManager = FindAnyObjectByType<StageSelectManager>();
        }

        // ボタンのクリックイベントをコードで登録
        Button btn = GetComponent<Button>();
        if (btn != null)
        {
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(OnButtonClick);
        }

        UpdateStageUI();
    }

    private void OnEnable()
    {
        // パネルを開き直したときにも最新の状態を反映する
        UpdateStageUI();
    }

    /// <summary>
    /// ステージの進行状況に応じてアイコンの色と「クリア済み」テキストを更新する
    /// </summary>
    public void UpdateStageUI()
    {
        bool isCleared = StageProgressManager.IsCleared(enemyForm, enemyLevel);
        bool isAttempted = StageProgressManager.IsAttempted(enemyForm, enemyLevel);

        // 1. シルエット制御（挑戦済み または クリア済み なら白、未挑戦なら黒）
        if (Icon != null)
        {
            if (enemyForm != null && enemyForm.formSprite != null)
            {
                Icon.sprite = enemyForm.formSprite;
            }
            Icon.color = (isAttempted || isCleared) ? Color.white : Color.black;
        }

        // 2. 「クリア済み」テキストの表示切り替え
        if (clearedText != null)
        {
            clearedText.gameObject.SetActive(isCleared);
        }
    }

    private void OnButtonClick()
    {
        SoundManager.Instance.PlaySE(SoundType.SeType.Click);

        // ボタンを押した時点でシルエットを解除して白にする
        StageProgressManager.MarkAsAttempted(enemyForm, enemyLevel);
        if (Icon != null)
        {
            Icon.color = Color.white;
        }

        if (stageSelectManager != null)
        {
            stageSelectManager.SelectStage(enemyForm, enemyLevel);
        }
        else
        {
            Debug.LogWarning("StageSelectManager が見つかりません！");
        }
    }
}