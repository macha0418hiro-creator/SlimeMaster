using UnityEngine;

public static class StageProgressManager
{
    private const string AttemptedPrefix = "Stage_Attempted_";
    private const string ClearedPrefix = "Stage_Cleared_";

    /// <summary>
    /// ステージを一意に識別するキーを生成する（例: "006_1"）
    /// </summary>
    private static string GetStageKey(SlimeForm enemyForm, int enemyLevel)
    {
        if (enemyForm == null) return "";
        string id = !string.IsNullOrEmpty(enemyForm.formId) ? enemyForm.formId : enemyForm.name;
        return $"{id}_{enemyLevel}";
    }

    /// <summary>
    /// ステージに挑戦済み（シルエット解除済み）として記録する
    /// </summary>
    public static void MarkAsAttempted(SlimeForm enemyForm, int enemyLevel)
    {
        string key = GetStageKey(enemyForm, enemyLevel);
        if (string.IsNullOrEmpty(key)) return;

        PlayerPrefs.SetInt(AttemptedPrefix + key, 1);
        PlayerPrefs.Save();
    }

    /// <summary>
    /// ステージに挑戦済みかどうかを取得する
    /// </summary>
    public static bool IsAttempted(SlimeForm enemyForm, int enemyLevel)
    {
        string key = GetStageKey(enemyForm, enemyLevel);
        if (string.IsNullOrEmpty(key)) return false;

        return PlayerPrefs.GetInt(AttemptedPrefix + key, 0) == 1;
    }

    /// <summary>
    /// ステージをクリア済みとして記録する（挑戦済みも同時にtrueにする）
    /// </summary>
    public static void MarkAsCleared(SlimeForm enemyForm, int enemyLevel)
    {
        string key = GetStageKey(enemyForm, enemyLevel);
        if (string.IsNullOrEmpty(key)) return;

        PlayerPrefs.SetInt(AttemptedPrefix + key, 1);
        PlayerPrefs.SetInt(ClearedPrefix + key, 1);
        PlayerPrefs.Save();
    }

    /// <summary>
    /// ステージがクリア済みかどうかを取得する
    /// </summary>
    public static bool IsCleared(SlimeForm enemyForm, int enemyLevel)
    {
        string key = GetStageKey(enemyForm, enemyLevel);
        if (string.IsNullOrEmpty(key)) return false;

        return PlayerPrefs.GetInt(ClearedPrefix + key, 0) == 1;
    }
}