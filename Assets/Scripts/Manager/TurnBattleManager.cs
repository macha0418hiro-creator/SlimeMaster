using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum BattleState
{
    Start,       // 戦闘開始処理
    PlayerTurn,  // プレイヤーのコマンド選択待ち
    EnemyTurn,   // 敵の行動処理
    Busy,        // アニメーションやダメージ処理中
    Win,         // 勝利
    Lose         // 敗北
}

public enum ActionType { Attack1, Attack2, Guard }

public class BattleAction
{
    public BattleMonster user;
    public BattleMonster target;
    public ActionType actionType;
    public SkillData skill;
}

public class TurnBattleManager : MonoBehaviour
{
    public BattleState currentState;

    [Header("参戦ユニット")]
    public BattleMonster playerUnit;
    public BattleMonster enemyUnit;

    [Header("プレイヤーのスライムデータ")]
    [SerializeField] private SlimeStatus playerSlimeStatus;

    [Header("テスト用の敵データ")]
    [SerializeField] private SlimeForm testEnemyForm;

    [Header("UI参照")]
    [SerializeField] private BattleUI battleUI;

    [Header("遷移先のホームシーン名")]
    [SerializeField] private string homeSceneName = "Home"; // 適宜シーン名に合わせて変更してください

    [Header("勝利時の報酬設定（インスペクターで編集可能）")]
    [SerializeField] private int rewardGold;          // 獲得ゴールド
    [SerializeField] private ItemData rewardItem;         // 獲得アイテムデータ
    [SerializeField] private int rewardItemCount;     // 獲得アイテムの個数

    void Start()
    {
        currentState = BattleState.Start;
        SetupBattle();
    }

    void SetupBattle()
    {
        // 1. 図鑑画面で選んだプレイヤーのスライムがあれば上書き
        if (BattleDataSender.SelectedSlimeForm != null && playerSlimeStatus != null)
        {
            playerSlimeStatus.currentForm = BattleDataSender.SelectedSlimeForm;
        }

        // 2. プレイヤー（スライム）のレベル＆ステータスをセットアップ
        if (playerSlimeStatus != null && playerSlimeStatus.currentForm != null)
        {
            // SlimeLevelManager からプレイヤーの現在レベルを取得（未配置時はデフォルト 1）
            int playerLevel = (SlimeLevelManager.Instance != null) ? SlimeLevelManager.Instance.CurrentLevel : 1;

            // レベルを反映してセットアップ
            playerUnit.SetupFromForm(playerSlimeStatus.currentForm, playerLevel);
            Debug.Log($"【プレイヤー参戦】{playerUnit.MonsterName} Lv.{playerLevel} (HP: {playerUnit.CurrentHp}/{playerUnit.MaxHp}, 攻撃: {playerUnit.Attack}, 防御: {playerUnit.Defense})");
        }
        else
        {
            Debug.LogWarning("プレイヤーのスライムデータ（SlimeStatus / currentForm）がセットされていません。");
        }

        // 3. 敵のセットアップ（ホーム画面からのデータ・レベルを優先）
        SlimeForm enemyFormToUse = testEnemyForm;
        int enemyLevelToUse = 1; // デフォルトレベル

        if (BattleDataSender.SelectedEnemyForm != null)
        {
            enemyFormToUse = BattleDataSender.SelectedEnemyForm;
            enemyLevelToUse = BattleDataSender.SelectedEnemyLevel; // 送信されたレベルを適用
        }

        if (enemyFormToUse != null)
        {
            // レベルを反映してセットアップ
            enemyUnit.SetupFromForm(enemyFormToUse, enemyLevelToUse);
            Debug.Log($"【敵参戦】{enemyUnit.MonsterName} Lv.{enemyLevelToUse} (HP: {enemyUnit.CurrentHp}/{enemyUnit.MaxHp}, 攻撃: {enemyUnit.Attack}, 防御: {enemyUnit.Defense})");

            // 敵の SlimeForm から報酬データを抽出し、個数の範囲内でランダム決定する
            rewardGold = enemyFormToUse.rewardGold;
            rewardItem = enemyFormToUse.rewardItem;

            if (enemyFormToUse.minRewardItemCount > enemyFormToUse.maxRewardItemCount)
            {
                enemyFormToUse.maxRewardItemCount = enemyFormToUse.minRewardItemCount;
            }
            rewardItemCount = Random.Range(enemyFormToUse.minRewardItemCount, enemyFormToUse.maxRewardItemCount + 1);
        }
        else
        {
            Debug.LogWarning("敵のデータ（SlimeForm）がセットされていません！");
        }

        // UIの初期表示（HPバー・名前）を全更新
        RefreshAllUI();

        if (battleUI != null)
        {
            battleUI.SetLog("戦闘開始！");
        }

        StartPlayerTurn();
    }

    /// <summary>
    /// UI（プレイヤーと敵のHPゲージ・テキスト）を一括更新する処理
    /// </summary>
    private void RefreshAllUI()
    {
        if (battleUI == null) return;

        // プレイヤーの画像スプライトを取得（currentForm から取得）
        Sprite playerSprite = (playerUnit != null) ? playerUnit.CurrentDisplaySprite : null;

        // 敵の画像スプライトを取得（enemyUnit が保持する Form から取得）
        Sprite enemySprite = (enemyUnit != null) ? enemyUnit.CurrentDisplaySprite : null;

        battleUI.UpdatePlayerUI(playerUnit.MonsterName, playerUnit.CurrentHp, playerUnit.MaxHp, playerSprite);
        battleUI.UpdateEnemyUI(enemyUnit.MonsterName, enemyUnit.CurrentHp, enemyUnit.MaxHp, enemySprite);

        // ボタンのCT状態を更新
        bool isPlayerTurn = (currentState == BattleState.PlayerTurn);
        battleUI.UpdateSkillButtonState(playerUnit.Attack1CoolTime, playerUnit.Attack2CoolTime, isPlayerTurn);
    }

    void StartPlayerTurn()
    {
        if (currentState == BattleState.Win || currentState == BattleState.Lose) return;

        currentState = BattleState.PlayerTurn;

        playerUnit.OnTurnStart();
        enemyUnit.OnTurnStart();

        RefreshAllUI();

        if (battleUI != null) battleUI.SetLog("あなたのターンです。\nコマンドを選んでください。");
    }

    // --- ボタンから呼ぶコマンド関数 ---

    public void OnNormalAttackButton()
    {
        if (currentState != BattleState.PlayerTurn) return;

        SoundManager.Instance.PlaySE(SoundType.SeType.Attack1);

        if (!playerUnit.CanUseSkill(0))
        {
            if (battleUI != null) battleUI.SetLog("その技はまだ使えません！");
            return;
        }
        ExecuteTurn(ActionType.Attack1);
    }

    public void OnSpecialAttackButton()
    {
        if (currentState != BattleState.PlayerTurn) return;

        SoundManager.Instance.PlaySE(SoundType.SeType.Attack2);

        if (!playerUnit.CanUseSkill(1))
        {
            if (battleUI != null) battleUI.SetLog("Attack2はクールダウン中です！");
            return;
        }
        ExecuteTurn(ActionType.Attack2);
    }

    public void OnGuardButton()
    {
        if (currentState != BattleState.PlayerTurn) return;

        SoundManager.Instance.PlaySE(SoundType.SeType.Guard);

        ExecuteTurn(ActionType.Guard);
    }

    // --- ターン一括処理 ---

    private void ExecuteTurn(ActionType playerChoice)
    {
        currentState = BattleState.Busy;

        RefreshAllUI();

        BattleAction playerAction = new BattleAction
        {
            user = playerUnit,
            target = enemyUnit,
            actionType = playerChoice,
            skill = playerChoice == ActionType.Attack1 ? playerUnit.GetSkill(0) :
                    playerChoice == ActionType.Attack2 ? playerUnit.GetSkill(1) : null
        };

        ActionType enemyChoice = DecideEnemyAction();
        BattleAction enemyAction = new BattleAction
        {
            user = enemyUnit,
            target = playerUnit,
            actionType = enemyChoice,
            skill = enemyChoice == ActionType.Attack1 ? enemyUnit.GetSkill(0) :
                    enemyChoice == ActionType.Attack2 ? enemyUnit.GetSkill(1) : null
        };

        StartCoroutine(ProcessActionsRoutine(playerAction, enemyAction));
    }

    private ActionType DecideEnemyAction()
    {
        int rand = Random.Range(0, 3);
        if (rand == 1 && !enemyUnit.CanUseSkill(1))
        {
            rand = 0;
        }
        return (ActionType)rand;
    }

    private IEnumerator ProcessActionsRoutine(BattleAction playerAct, BattleAction enemyAct)
    {
        BattleAction firstAct = playerAct;
        BattleAction secondAct = enemyAct;

        if (enemyAct.actionType == ActionType.Guard && playerAct.actionType != ActionType.Guard)
        {
            firstAct = enemyAct;
            secondAct = playerAct;
        }

        yield return StartCoroutine(ExecuteSingleAction(firstAct));
        if (CheckBattleEnd()) yield break;

        yield return StartCoroutine(ExecuteSingleAction(secondAct));
        if (CheckBattleEnd()) yield break;

        StartPlayerTurn();
    }

    private IEnumerator ExecuteSingleAction(BattleAction action)
    {
        if (action.actionType == ActionType.Guard)
        {
            action.user.IsGuarding = true;
            if (battleUI != null) battleUI.SetLog($"{action.user.MonsterName} は\n身構えている！（ガード）");
            yield return new WaitForSeconds(0.8f);
        }
        else
        {
            int skillIndex = action.actionType == ActionType.Attack1 ? 0 : 1;
            action.user.SetCoolTime(skillIndex, action.skill);

            string skillName = action.skill != null ? action.skill.skillName : "攻撃";
            if (battleUI != null) battleUI.SetLog($"{action.user.MonsterName} の\n {skillName}！");
            yield return new WaitForSeconds(0.8f);

            action.target.TakeSkillDamage(action.user, action.skill);
            RefreshAllUI();
            yield return new WaitForSeconds(1.0f);
        }
    }

    private bool CheckBattleEnd()
    {
        if (enemyUnit.CurrentHp <= 0)
        {
            currentState = BattleState.Win;

            // 現在のステージ（敵フォーム＆敵レベル）をクリア済みとして記録する
            if (enemyUnit.CurrentForm != null)
            {
                StageProgressManager.MarkAsCleared(enemyUnit.CurrentForm, BattleDataSender.SelectedEnemyLevel);
            }

            if (battleUI != null)
            {
                battleUI.SetLog($"【勝利！】 {enemyUnit.MonsterName} を倒した！");

                SoundManager.Instance.PlaySE(SoundType.SeType.Win);

                // 勝利リザルトの表示
                battleUI.ShowWinResult(rewardGold, rewardItem, rewardItemCount);
            }

            // 報酬を実際に付与する処理
            GrantRewards();
            return true;
        }

        if (playerUnit.CurrentHp <= 0)
        {
            currentState = BattleState.Lose;
            if (battleUI != null)
            {
                battleUI.SetLog("【敗北...】スライムは倒れた");

                SoundManager.Instance.PlaySE(SoundType.SeType.Lose);

                // 敗北リザルトの表示
                battleUI.ShowLoseResult();
            }
            return true;
        }

        return false;
    }

    /// <summary>
    /// 勝利時の報酬をプレイヤーに付与する
    /// </summary>
    private void GrantRewards()
    {
        // 1. ゴールド付与（PlayerDataManager経由）
        if (PlayerDataManager.Instance != null)
        {
            PlayerDataManager.Instance.AddGold(rewardGold);
            Debug.Log($"[報酬] {rewardGold} G を獲得しました！");
        }

        // 2. アイテム付与（DontDestroyOnLoad化された InventoryManager を参照）
        if (rewardItem != null && InventoryManager.Instance != null)
        {
            InventoryManager.Instance.AddItem(rewardItem, rewardItemCount);
            Debug.Log($"[報酬] {rewardItem.itemName} を {rewardItemCount}個 獲得しました！");
        }
    }

    /// <summary>
    /// ホーム画面へ戻るボタンから呼び出す関数
    /// </summary>
    public void ReturnToHome()
    {

        SoundManager.Instance.PlaySE(SoundType.SeType.Click);

        SceneManager.LoadScene(homeSceneName);
    }
}