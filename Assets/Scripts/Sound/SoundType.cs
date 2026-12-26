using UnityEngine;

public class SoundType : MonoBehaviour
{
    public enum SeType
    {
        Click,      // 決定
        Cancel,     // キャンセル
        Attack1,    // 攻撃1
        Attack2,    // 攻撃2
        HitNomal,   // 通常ヒット
        HitWeak,    // 弱点ヒット
        HitResist,  // 耐性・半減ヒット
        Guard,      // ガード
        Win,        // 勝利
        Lose,       // 敗北
        Failure,    // 失敗
        Success,    // 成功
        Give,       // 与える
        Get,        // ゲット
        Upgrade,    // 強化
        Set,        // キャラクターセット
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
