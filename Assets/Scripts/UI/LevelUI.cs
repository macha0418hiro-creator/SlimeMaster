using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelUI : MonoBehaviour
{
    [Header("UI要素の参照")]
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI expText;
    [SerializeField] private Slider expSlider;

    private void OnEnable()
    {
        if (SlimeLevelManager.Instance != null)
        {
            SlimeLevelManager.Instance.OnExpOrLevelChanged += UpdateLevelUI;

            // 即座に現在の値を反映
            UpdateLevelUI(
                SlimeLevelManager.Instance.CurrentLevel,
                SlimeLevelManager.Instance.CurrentExp,
                SlimeLevelManager.Instance.MaxExpToNextLevel
            );
        }
    }

    private void OnDisable()
    {
        if (SlimeLevelManager.Instance != null)
        {
            SlimeLevelManager.Instance.OnExpOrLevelChanged -= UpdateLevelUI;
        }
    }

    private void UpdateLevelUI(int level, int currentExp, int maxExp)
    {
        if (levelText != null)
        {
            levelText.text = $"Lv. {level}";
        }

        if (expText != null)
        {
            expText.text = $"Exp: {currentExp} / {maxExp}";
        }

        if (expSlider != null)
        {
            expSlider.maxValue = maxExp;
            expSlider.value = currentExp;
        }
    }
}