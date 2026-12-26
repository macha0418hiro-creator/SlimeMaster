using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum TrainingDifficulty
{
    Easy,   // 簡単
    Normal, // 普通
    Hard    // 難しい
}

public class TrainingUI : MonoBehaviour
{
    [Header("UI参照")]
    [SerializeField] private Button easyButton;
    [SerializeField] private Button normalButton;
    [SerializeField] private Button hardButton;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private TextMeshProUGUI statusMessageText;

    [Header("インターバル設定")]
    [SerializeField] private float intervalSeconds = 180f; // 共通のインターバル時間（秒）

    [Header("獲得経験値設定")]
    [SerializeField] private int easyExp = 30;
    [SerializeField] private int normalExp = 70;
    [SerializeField] private int hardExp = 150;

    [Header("ミニゲームマネージャー参照")]
    [SerializeField] private TrainingMinigameManager minigameManager;

    [Header("デバッグ設定")]
    [SerializeField] private bool enableDebugKey = false; // デバッグ設定を外せるように変数化

    private const string TrainingEndTimeKey = "TrainingEndTimeBinary_V3"; // キーを更新
    private DateTime targetEndTime; // 終了目標の実際の時刻
    private bool isTrainingOnCooldown = false;

    private void Start()
    {
        if (easyButton != null) easyButton.onClick.AddListener(() => OnSelectDifficulty(TrainingDifficulty.Easy));
        if (normalButton != null) normalButton.onClick.AddListener(() => OnSelectDifficulty(TrainingDifficulty.Normal));
        if (hardButton != null) hardButton.onClick.AddListener(() => OnSelectDifficulty(TrainingDifficulty.Hard));

        CheckCooldownState();
    }

    private void OnEnable()
    {
        // 別の画面から戻ってきてこのパネルが再表示された時に正確な時間を再計算
        CheckCooldownState();
    }

    private void Update()
    {
        // デバッグ設定がONのときだけRキーでリセット可能
        if (enableDebugKey && Input.GetKeyDown(KeyCode.R))
        {
            ResetTrainingTimer();
        }

        if (isTrainingOnCooldown)
        {
            // 現在の現実時間と目標終了時刻の差分を計算
            TimeSpan remaining = targetEndTime - DateTime.UtcNow;

            if (remaining.TotalSeconds <= 0)
            {
                isTrainingOnCooldown = false;
                PlayerPrefs.DeleteKey(TrainingEndTimeKey);
                UpdateUIState();
            }
            else
            {
                UpdateTimerText(remaining);
            }
        }
    }

    /// <summary>
    /// 保存されている終了時刻を読み込んでクールダウン状態をチェック
    /// </summary>
    private void CheckCooldownState()
    {
        if (PlayerPrefs.HasKey(TrainingEndTimeKey))
        {
            // Binary形式で保存された値をDateTimeに復元
            long binaryTime = Convert.ToInt64(PlayerPrefs.GetString(TrainingEndTimeKey, "0"));
            targetEndTime = DateTime.FromBinary(binaryTime);

            TimeSpan remaining = targetEndTime - DateTime.UtcNow;

            if (remaining.TotalSeconds > 0)
            {
                isTrainingOnCooldown = true;
            }
            else
            {
                isTrainingOnCooldown = false;
                PlayerPrefs.DeleteKey(TrainingEndTimeKey);
            }
        }
        else
        {
            isTrainingOnCooldown = false;
        }

        UpdateUIState();
    }

    /// <summary>
    /// 難易度ボタンが押された時の処理
    /// </summary>
    private void OnSelectDifficulty(TrainingDifficulty difficulty)
    {
        if (isTrainingOnCooldown) return;

        SoundManager.Instance.PlaySE(SoundType.SeType.Click);

        int rewardExp = 0;
        switch (difficulty)
        {
            case TrainingDifficulty.Easy: rewardExp = easyExp; break;
            case TrainingDifficulty.Normal: rewardExp = normalExp; break;
            case TrainingDifficulty.Hard: rewardExp = hardExp; break;
        }

        // ミニゲームマネージャーを呼び出してミニゲームを開始
        if (minigameManager != null)
        {
            minigameManager.StartMinigame(difficulty, rewardExp);
        }
        else
        {
            Debug.LogError("TrainingMinigameManager がアタッチされていません！");
        }
    }

    /// <summary>
    /// ミニゲーム終了時に獲得した最終Expを受け取って処理を完了する
    /// </summary>
    public void OnCompleteTrainingWithExp(int gainedExp)
    {
        // 1. 計算された最終経験値（クリア時全額 / 失敗時計算値）をプレイヤーに付与
        if (SlimeLevelManager.Instance != null)
        {
            SlimeLevelManager.Instance.AddExp(gainedExp);
        }

        // 2. インターバルの開始＆保存
        targetEndTime = DateTime.UtcNow.AddSeconds(intervalSeconds);
        PlayerPrefs.SetString(TrainingEndTimeKey, targetEndTime.ToBinary().ToString());
        PlayerPrefs.Save();

        isTrainingOnCooldown = true;
        UpdateUIState();
    }

    [ContextMenu("Debug: Reset Timer")]
    public void ResetTrainingTimer()
    {
        isTrainingOnCooldown = false;
        PlayerPrefs.DeleteKey(TrainingEndTimeKey);
        PlayerPrefs.Save();
        UpdateUIState();
        Debug.Log("[デバッグ] トレーニングのタイマーを強制リセットしました！");
    }

    private void UpdateUIState()
    {
        bool canTrain = !isTrainingOnCooldown;

        if (easyButton != null) easyButton.interactable = canTrain;
        if (normalButton != null) normalButton.interactable = canTrain;
        if (hardButton != null) hardButton.interactable = canTrain;

        if (canTrain)
        {
            if (timerText != null) timerText.text = "トレーニング可能！";
            if (statusMessageText != null) statusMessageText.text = "難易度を選択してください";
        }
        else
        {
            TimeSpan remaining = targetEndTime - DateTime.UtcNow;
            UpdateTimerText(remaining);
            if (statusMessageText != null) statusMessageText.text = "スライムが休憩中です…";
        }
    }

    private void UpdateTimerText(TimeSpan remaining)
    {
        if (timerText == null) return;

        int totalSeconds = Mathf.Max(0, (int)remaining.TotalSeconds);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        timerText.text = $"次のトレーニングまで {minutes:D2}:{seconds:D2}";
    }
}