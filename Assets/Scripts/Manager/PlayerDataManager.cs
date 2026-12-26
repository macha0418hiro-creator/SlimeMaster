using System;
using UnityEngine;

public class PlayerDataManager : MonoBehaviour
{
    public static PlayerDataManager Instance { get; private set; }

    [Header("所持金設定")]
    [SerializeField] private int currentGold = 1000; // 初期所持金

    public int CurrentGold => currentGold;

    // 所持金が変動したときに通知するイベント
    public event Action<int> OnGoldChanged;

    private void Awake()
    {
        // シングルトンパターンの適用（シーンをまたいでも消えないようにする場合）
        if (Instance == null)
        {
            Instance = this;
            // DontDestroyOnLoad(gameObject); // 必要に応じてコメントアウトを外してください
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // 起動時に現在の所持金を一度通知してUIを初期化する
        OnGoldChanged?.Invoke(currentGold);
    }

    /// <summary>
    /// 所持金を追加する
    /// </summary>
    public void AddGold(int amount)
    {
        if (amount <= 0) return;
        currentGold += amount;
        OnGoldChanged?.Invoke(currentGold);
    }

    /// <summary>
    /// 所持金を消費する（足りない場合はfalseを返す）
    /// </summary>
    public bool ConsumeGold(int amount)
    {
        if (amount <= 0) return true;

        if (currentGold >= amount)
        {
            currentGold -= amount;
            OnGoldChanged?.Invoke(currentGold);
            return true;
        }

        Debug.Log("所持金が足りません！");
        return false;
    }
}