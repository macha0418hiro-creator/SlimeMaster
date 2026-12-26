using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class VolumeSettingsUI : MonoBehaviour
{
    [Header("音量スライダー（0.0 〜 1.0）")]
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider bgmSlider;
    [SerializeField] private Slider seSlider;

    [Header("数値表示（任意・TextMeshPro）")]
    [SerializeField] private TextMeshProUGUI masterPercentText;
    [SerializeField] private TextMeshProUGUI bgmPercentText;
    [SerializeField] private TextMeshProUGUI sePercentText;

    private void OnEnable()
    {
        SyncSlidersFromManager();
        RegisterListeners();
    }

    private void OnDisable()
    {
        UnregisterListeners();
    }

    private void SyncSlidersFromManager()
    {
        if (SoundManager.Instance == null) return;

        SetSliderWithoutNotify(masterSlider, SoundManager.Instance.MasterVolume);
        SetSliderWithoutNotify(bgmSlider, SoundManager.Instance.BgmVolume);
        SetSliderWithoutNotify(seSlider, SoundManager.Instance.SeVolume);

        UpdatePercentTexts(
            SoundManager.Instance.MasterVolume,
            SoundManager.Instance.BgmVolume,
            SoundManager.Instance.SeVolume
        );
    }

    private void SetSliderWithoutNotify(Slider slider, float value)
    {
        if (slider == null) return;
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.SetValueWithoutNotify(value);
    }

    private void RegisterListeners()
    {
        if (masterSlider != null) masterSlider.onValueChanged.AddListener(OnMasterChanged);
        if (bgmSlider != null) bgmSlider.onValueChanged.AddListener(OnBgmChanged);
        if (seSlider != null) seSlider.onValueChanged.AddListener(OnSeChanged);
    }

    private void UnregisterListeners()
    {
        if (masterSlider != null) masterSlider.onValueChanged.RemoveListener(OnMasterChanged);
        if (bgmSlider != null) bgmSlider.onValueChanged.RemoveListener(OnBgmChanged);
        if (seSlider != null) seSlider.onValueChanged.RemoveListener(OnSeChanged);
    }

    private void OnMasterChanged(float value)
    {
        if (SoundManager.Instance != null) SoundManager.Instance.SetMasterVolume(value);
        UpdatePercentLabel(masterPercentText, value);
    }

    private void OnBgmChanged(float value)
    {
        if (SoundManager.Instance != null) SoundManager.Instance.SetBgmVolume(value);
        UpdatePercentLabel(bgmPercentText, value);
    }

    private void OnSeChanged(float value)
    {
        if (SoundManager.Instance != null) SoundManager.Instance.SetSeVolume(value);
        UpdatePercentLabel(sePercentText, value);
    }

    private void UpdatePercentTexts(float master, float bgm, float se)
    {
        UpdatePercentLabel(masterPercentText, master);
        UpdatePercentLabel(bgmPercentText, bgm);
        UpdatePercentLabel(sePercentText, se);
    }

    private void UpdatePercentLabel(TextMeshProUGUI label, float value)
    {
        if (label != null)
        {
            label.text = $"{Mathf.RoundToInt(value * 100f)}%";
        }
    }
}