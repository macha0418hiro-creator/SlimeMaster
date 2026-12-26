using UnityEngine;
using UnityEngine.SceneManagement;

public class StageSelectManager : MonoBehaviour
{
    [Header("遷移先のバトルシーン名")]
    [SerializeField] private string battleSceneName = "BattleScene";

    /// <summary>
    /// ステージ選択ボタン（UI Button）の OnClick から呼び出す関数
    /// </summary>
    /// <param name="enemyForm">対戦相手の SlimeForm</param>
    /// <param name="enemyLevel">対戦相手のレベル（デフォルト: 1）</param>
    public void SelectStage(SlimeForm enemyForm, int enemyLevel = 1)
    {
        if (enemyForm == null)
        {
            Debug.LogWarning("対戦相手の SlimeForm がセットされていません！");
            return;
        }

        // 静的クラスに選択された敵データとレベルを保存
        BattleDataSender.SelectedEnemyForm = enemyForm;
        BattleDataSender.SelectedEnemyLevel = enemyLevel;

        // バトルシーンへ遷移
        SceneManager.LoadScene(battleSceneName);
    }
}