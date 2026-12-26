using UnityEngine;

public static class SlimeBookUnlockManager
{
    private const string UNLOCK_KEY_PREFIX = "SlimeBook_Unlocked_";

    /// <summary>
    /// 指定したスライムのフォームIDを図鑑に登録（解放）する
    /// 適応画面などでスライムを作成・進化させた際に呼び出してください
    /// </summary>
    public static void UnlockSlime(string formId)
    {
        if (string.IsNullOrEmpty(formId)) return;

        // ノーマルスライムなどは最初からですが、念のため保存処理を通してもOKです
        PlayerPrefs.SetInt(UNLOCK_KEY_PREFIX + formId, 1);
        PlayerPrefs.Save();

        Debug.Log($"[図鑑] No.{formId} のスライムが新しく図鑑に登録されました！");
    }

    /// <summary>
    /// 指定したスライムが解放済みかどうかを返す
    /// </summary>
    public static bool IsUnlocked(string formId)
    {
        // ノーマルスライム（例: "001" や "slime_01" など）は最初から無条件で解放する場合
        if (formId == "001" || formId == "slime_01")
        {
            return true;
        }

        // セーブデータ（PlayerPrefs）を確認
        return PlayerPrefs.GetInt(UNLOCK_KEY_PREFIX + formId, 0) == 1;
    }
}