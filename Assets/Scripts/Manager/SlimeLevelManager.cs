using System;
using UnityEngine;

public class SlimeLevelManager : MonoBehaviour
{
    public static SlimeLevelManager Instance { get; private set; }

    [Header("レベル・経験値設定")]
    [SerializeField] private int currentLevel = 1;
    [SerializeField] private int currentExp = 0;
    [SerializeField] private int baseExpToNextLevel = 100;
    [SerializeField] private float expScalingFactor = 1.5f;

    public int CurrentLevel => currentLevel;
    public int CurrentExp => currentExp;
    public int MaxExpToNextLevel => Mathf.RoundToInt(baseExpToNextLevel * Mathf.Pow(expScalingFactor, currentLevel - 1));

    public event Action<int, int, int> OnExpOrLevelChanged;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // 起動時に強制通知
        ForceUpdateUI();
    }

    public void AddExp(int amount)
    {
        if (amount <= 0) return;

        currentExp += amount;
        Debug.Log($"{amount} の経験値を獲得！ (Exp: {currentExp}/{MaxExpToNextLevel})");

        while (currentExp >= MaxExpToNextLevel)
        {
            currentExp -= MaxExpToNextLevel;
            currentLevel++;
            Debug.Log($"🎉 レベルアップ！ Lv.{currentLevel} になった！");
        }

        ForceUpdateUI();
    }

    public void ForceUpdateUI()
    {
        OnExpOrLevelChanged?.Invoke(currentLevel, currentExp, MaxExpToNextLevel);
    }
}