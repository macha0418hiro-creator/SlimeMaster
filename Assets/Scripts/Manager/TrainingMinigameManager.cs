using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum TrainingAction
{
    StrongAttack, // 強攻撃(0)
    WeakAttack,   // 弱攻撃(1)
    Parry         // 受け流し(2)
}

public class TrainingMinigameManager : MonoBehaviour
{
    [Header("UI参照")]
    [SerializeField] private GameObject minigamePanel;       // ミニゲーム画面全体
    [SerializeField] private TextMeshProUGUI timerText;      // ミニゲームの制限時間表示
    [SerializeField] private TextMeshProUGUI scarecrowIntentText; // 案山子の次の行動の予兆表示
    [SerializeField] private TextMeshProUGUI battleLogText;  // 勝敗や結果のログ表示
    [SerializeField] private Slider playerHpSlider;          // プレイヤーHPゲージ
    [SerializeField] private Slider scarecrowHpSlider;       // 案山子HPゲージ
    [SerializeField] private Slider actionTimerSlider;       // 1ターンの選択制限時間ゲージ

    [Header("カットイン演出UI")]
    [SerializeField] private GameObject cutinPanel;          // カットイン用パネル
    [SerializeField] private TextMeshProUGUI cutinText;      // カットインテキスト
    [SerializeField] private float cutinDuration = 1.5f;     // カットインの表示時間（秒）

    [Header("ボタン参照")]
    [SerializeField] private Button strongAttackButton;
    [SerializeField] private Button weakAttackButton;
    [SerializeField] private Button parryButton;

    [Header("案山子アニメーション参照")]
    [SerializeField] private Animator scarecrowAnimator;

    [Header("ゲーム設定")]
    [SerializeField] private int maxPlayerHp = 100;

    // 難易度別 案山子HP設定
    [Header("難易度別 案山子HP設定")]
    [SerializeField] private int easyScarecrowHp = 30;
    [SerializeField] private int normalScarecrowHp = 50;
    [SerializeField] private int hardScarecrowHp = 80;

    // 難易度ごとのパラメータ
    private float turnDecisionTime = 3f;
    private float scarecrowInterval = 2f;
    private int baseRewardExp = 30;

    private int currentPlayerHp;
    private int currentScarecrowHp;
    private int maxScarecrowHp;
    private float currentDecisionTimer;
    private bool isPlaying = false;
    private bool isProcessingCutin = false;

    private TrainingAction nextScarecrowAction;
    private TrainingDifficulty currentDifficulty;

    private float totalMatchTime = 30f;
    private float remainingMatchTimer;

    private void Start()
    {
        if (strongAttackButton != null) strongAttackButton.onClick.AddListener(() => OnPlayerSelectedAction(TrainingAction.StrongAttack));
        if (weakAttackButton != null) weakAttackButton.onClick.AddListener(() => OnPlayerSelectedAction(TrainingAction.WeakAttack));
        if (parryButton != null) parryButton.onClick.AddListener(() => OnPlayerSelectedAction(TrainingAction.Parry));

        if (minigamePanel != null) minigamePanel.SetActive(false);
        if (cutinPanel != null) cutinPanel.SetActive(false);
    }

    private void Update()
    {
        if (!isPlaying || isProcessingCutin) return;

        // 全体制限時間のカウントダウン
        UpdateMatchTimer(Time.deltaTime);

        currentDecisionTimer -= Time.deltaTime;
        if (actionTimerSlider != null)
        {
            actionTimerSlider.value = currentDecisionTimer / turnDecisionTime;
        }

        if (currentDecisionTimer <= 0f)
        {
            OnTimeout();
        }
    }

    /// <summary>
    /// 全体制限時間を減算し、UIや終了条件をチェックする共通メソッド
    /// </summary>
    private void UpdateMatchTimer(float deltaTime)
    {
        remainingMatchTimer -= deltaTime;
        if (remainingMatchTimer < 0f) remainingMatchTimer = 0f;

        if (timerText != null)
        {
            timerText.text = $"残り時間: {Mathf.Ceil(remainingMatchTimer)}秒";
        }

        if (remainingMatchTimer <= 0f && isPlaying)
        {
            EndMinigame(false); // 時間切れで敗北
        }
    }

    public void StartMinigame(TrainingDifficulty difficulty, int rewardExp)
    {
        currentDifficulty = difficulty;
        baseRewardExp = rewardExp;

        switch (difficulty)
        {
            case TrainingDifficulty.Easy:
                turnDecisionTime = 4.0f;
                scarecrowInterval = 2.0f;
                totalMatchTime = 25f;
                maxScarecrowHp = easyScarecrowHp;
                if (scarecrowAnimator != null) scarecrowAnimator.speed = 0.8f;
                break;
            case TrainingDifficulty.Normal:
                turnDecisionTime = 2.0f;
                scarecrowInterval = 1.0f;
                totalMatchTime = 40f;
                maxScarecrowHp = normalScarecrowHp;
                if (scarecrowAnimator != null) scarecrowAnimator.speed = 1.0f;
                break;
            case TrainingDifficulty.Hard:
                turnDecisionTime = 1.0f;
                scarecrowInterval = 0.5f;
                totalMatchTime = 50f;
                maxScarecrowHp = hardScarecrowHp;
                if (scarecrowAnimator != null) scarecrowAnimator.speed = 1.3f;
                break;
        }

        currentPlayerHp = maxPlayerHp;
        currentScarecrowHp = maxScarecrowHp;
        remainingMatchTimer = totalMatchTime;

        UpdateHpUI();

        if (minigamePanel != null) minigamePanel.SetActive(true);
        if (cutinPanel != null) cutinPanel.SetActive(false);

        isProcessingCutin = false;
        isPlaying = true;

        // 初回開始時はフラグをリセットし、すぐに最初の予兆へ
        if (scarecrowAnimator != null)
        {
            scarecrowAnimator.SetBool("IsIntent", false);
        }

        DecideScarecrowNextAction();
        ResetTurnTimer();
    }

    private void OnPlayerSelectedAction(TrainingAction playerAction)
    {
        if (!isPlaying || isProcessingCutin) return;

        SoundManager.Instance.PlaySE(SoundType.SeType.Click);
        StartCoroutine(ResolveTurnWithCutin(playerAction));
    }

    private void OnTimeout()
    {
        StartCoroutine(ResolveTimeoutWithCutin());
    }

    private IEnumerator ResolveTurnWithCutin(TrainingAction playerAction)
    {
        isProcessingCutin = true;

        // 攻撃時アニメーションへ移行（攻撃モーションを再生し、そのままそのポーズで留める）
        if (scarecrowAnimator != null)
        {
            scarecrowAnimator.SetBool("IsIntent", false); // 予兆を解除
            scarecrowAnimator.SetInteger("AttackType", (int)nextScarecrowAction);
            scarecrowAnimator.ResetTrigger("DoAttack");
            scarecrowAnimator.SetTrigger("DoAttack");
        }

        string playerActionName = GetActionName(playerAction);
        string scarecrowActionName = GetActionName(nextScarecrowAction);
        string cutinMessage = "";

        if (playerAction == nextScarecrowAction)
        {
            int damage = 10;
            currentPlayerHp = Mathf.Max(0, currentPlayerHp - damage);
            currentScarecrowHp = Mathf.Max(0, currentScarecrowHp - damage);

            cutinMessage = "DRAW!\n相打ち！";
            if (battleLogText != null)
                battleLogText.text = $"あいこ！ お互いに [{playerActionName}] がぶつかり合い、双方 {damage} ダメージを受けた！";
        }
        else if (IsPlayerWin(playerAction, nextScarecrowAction))
        {
            int damage = 15;
            currentScarecrowHp = Mathf.Max(0, currentScarecrowHp - damage);

            cutinMessage = "SUCCESS!\n反撃成功！";
            if (battleLogText != null) battleLogText.text = $"【優位！】 案山子の [{scarecrowActionName}] に対して [{playerActionName}] を合わせ、反撃した！";
        }
        else
        {
            int damage = 15;
            currentPlayerHp = Mathf.Max(0, currentPlayerHp - damage);

            cutinMessage = "BAD!\n直撃！";
            if (battleLogText != null) battleLogText.text = $"【被弾】 案山子の [{scarecrowActionName}] を読み切れず、直撃を受けてしまった…";
        }

        UpdateHpUI();

        // 1. カットイン表示
        ShowCutin(cutinMessage);
        yield return new WaitForSeconds(cutinDuration);
        HideCutin();

        // 勝敗チェック
        if (CheckGameEnd()) yield break;

        // 2. scarecrowInterval の間は、攻撃モーションのポーズを維持したまま待機
        if (scarecrowIntentText != null)
        {
            scarecrowIntentText.text = "案山子が次の攻撃の体勢を整えている…";
        }

        float elapsedInterval = 0f;
        while (elapsedInterval < scarecrowInterval)
        {
            if (!isPlaying) yield break;

            float dt = Time.deltaTime;
            elapsedInterval += dt;
            UpdateMatchTimer(dt); // インターバル中も全体時間を進める

            if (CheckGameEnd()) yield break; // タイムアウト等で時間切れになった場合

            yield return null;
        }

        // 3. 待機時間が終わったここで初めて次の攻撃の予兆を決定してAnimatorに伝える
        DecideScarecrowNextAction();
        ResetTurnTimer();
        isProcessingCutin = false;
    }

    private IEnumerator ResolveTimeoutWithCutin()
    {
        isProcessingCutin = true;

        // タイムアウト時も同様に攻撃モーションを再生してポーズを維持
        if (scarecrowAnimator != null)
        {
            scarecrowAnimator.SetBool("IsIntent", false);
            scarecrowAnimator.SetInteger("AttackType", (int)nextScarecrowAction);
            scarecrowAnimator.SetTrigger("DoAttack");
        }

        if (battleLogText != null) battleLogText.text = "反応が遅れた！ 案山子の攻撃を受けてしまった！";

        int damage = 15;
        currentPlayerHp = Mathf.Max(0, currentPlayerHp - damage);
        UpdateHpUI();

        ShowCutin("TOO SLOW!\n無防備！");
        yield return new WaitForSeconds(cutinDuration);
        HideCutin();

        if (CheckGameEnd()) yield break;

        if (scarecrowIntentText != null)
        {
            scarecrowIntentText.text = "案山子が次の攻撃の体勢を整えている…";
        }

        float elapsedInterval = 0f;
        while (elapsedInterval < scarecrowInterval)
        {
            if (!isPlaying) yield break;

            float dt = Time.deltaTime;
            elapsedInterval += dt;
            UpdateMatchTimer(dt);

            if (CheckGameEnd()) yield break;

            yield return null;
        }

        DecideScarecrowNextAction();
        ResetTurnTimer();
        isProcessingCutin = false;
    }

    private bool CheckGameEnd()
    {
        if (currentScarecrowHp <= 0)
        {
            EndMinigame(true);
            return true;
        }
        else if (currentPlayerHp <= 0 || remainingMatchTimer <= 0)
        {
            EndMinigame(false);
            return true;
        }
        return false;
    }

    private void ShowCutin(string message)
    {
        if (cutinPanel != null) cutinPanel.SetActive(true);
        if (cutinText != null) cutinText.text = message;
    }

    private void HideCutin()
    {
        if (cutinPanel != null) cutinPanel.SetActive(false);
    }

    private bool IsPlayerWin(TrainingAction player, TrainingAction scarecrow)
    {
        if (player == TrainingAction.StrongAttack && scarecrow == TrainingAction.WeakAttack) return true;
        if (player == TrainingAction.WeakAttack && scarecrow == TrainingAction.Parry) return true;
        if (player == TrainingAction.Parry && scarecrow == TrainingAction.StrongAttack) return true;
        return false;
    }

    private string GetActionName(TrainingAction action)
    {
        switch (action)
        {
            case TrainingAction.StrongAttack: return "強攻撃";
            case TrainingAction.WeakAttack: return "弱攻撃";
            case TrainingAction.Parry: return "受け流し";
            default: return "";
        }
    }

    private void DecideScarecrowNextAction()
    {
        int rand = UnityEngine.Random.Range(0, 3);
        nextScarecrowAction = (TrainingAction)rand;

        // 待機時間が明けたこのタイミングでAnimatorに次の予兆を伝える
        if (scarecrowAnimator != null)
        {
            scarecrowAnimator.SetInteger("ActionType", (int)nextScarecrowAction);
            scarecrowAnimator.SetBool("IsIntent", true);
        }

        if (scarecrowIntentText != null)
        {
            string hint = "";
            switch (nextScarecrowAction)
            {
                case TrainingAction.StrongAttack: hint = "案山子が大きく振りかぶっている！（強攻撃の予兆）"; break;
                case TrainingAction.WeakAttack: hint = "案山子が素早く身構えている！（弱攻撃の予兆）"; break;
                case TrainingAction.Parry: hint = "案山子が重心を低くして待ち構えている！（受け流しの予兆）"; break;
            }
            scarecrowIntentText.text = hint;
        }
    }

    private void ResetTurnTimer()
    {
        currentDecisionTimer = turnDecisionTime;
    }

    private void UpdateHpUI()
    {
        if (playerHpSlider != null)
        {
            playerHpSlider.maxValue = maxPlayerHp;
            playerHpSlider.value = currentPlayerHp;
        }
        if (scarecrowHpSlider != null)
        {
            scarecrowHpSlider.maxValue = maxScarecrowHp;
            scarecrowHpSlider.value = currentScarecrowHp;
        }
    }

    private void EndMinigame(bool isClear)
    {
        isPlaying = false;
        isProcessingCutin = false;

        if (cutinPanel != null) cutinPanel.SetActive(false);
        if (minigamePanel != null) minigamePanel.SetActive(false);

        int finalExp = 0;

        if (isClear)
        {
            // クリア時：制限時間内に倒せた場合はボーナスとして1.2倍（小数点切り捨て）
            finalExp = Mathf.FloorToInt(baseRewardExp * 1.2f);
            Debug.Log($"トレーニングクリア！ボーナス1.2倍適用！ 獲得Exp: {finalExp}");
        }
        else
        {
            // 失敗時：基準Expの半分 × 制限タイマーの経過割合（小数点切り捨て）
            float elapsedRatio = (totalMatchTime - remainingMatchTimer) / totalMatchTime;
            elapsedRatio = Mathf.Clamp01(elapsedRatio);

            float halfExp = baseRewardExp / 2f;
            finalExp = Mathf.FloorToInt(halfExp * elapsedRatio);
            Debug.Log($"トレーニング失敗。 獲得Exp: {finalExp}");
        }

        TrainingUI trainingUI = FindAnyObjectByType<TrainingUI>();
        if (trainingUI != null)
        {
            trainingUI.OnCompleteTrainingWithExp(finalExp);
        }
    }
}