using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum PotState
{
    Locked,     // 未開放
    Empty,      // 空き（植えられる）
    Growing,    // 成長中
    Ready       // 収穫可能
}

public class PotSlotUI : MonoBehaviour
{
    [Header("UIパーツ")]
    [SerializeField] private Image plantImage;              // 鉢・植物の表示画像
    [SerializeField] private TextMeshProUGUI statusText;    // 「空き」「12秒」「収穫！」等
    [SerializeField] private Button actionButton;           // 収穫タップ用ボタン
    [SerializeField] private GameObject lockOverlay;        // 未開放時の鍵表示など

    [Header("スプライト素材")]
    [SerializeField] private Sprite emptyPotSprite;         // 空の鉢画像

    private int potIndex;
    private PotState currentState = PotState.Locked;
    private CropData currentCrop;
    private float remainingTime;
    private Action<int> onHarvestCallback;

    // 非表示時の経過時間を計算するための時刻記録
    private DateTime lastUpdateTime;

    public PotState CurrentState => currentState;
    public int PotIndex => potIndex;

    public void Setup(int index, Action<int> onHarvest)
    {
        potIndex = index;
        onHarvestCallback = onHarvest;
        if (actionButton != null)
        {
            actionButton.onClick.RemoveAllListeners();
            actionButton.onClick.AddListener(OnClickPot);
        }
    }

    // パネルがアクティブ（表示）になった際に、非表示中の経過時間を計算してタイマーを進める
    private void OnEnable()
    {
        if (currentState == PotState.Growing)
        {
            TimeSpan timePassed = DateTime.Now - lastUpdateTime;
            float elapsedSeconds = (float)timePassed.TotalSeconds;

            remainingTime -= elapsedSeconds;

            if (remainingTime <= 0f)
            {
                remainingTime = 0f;
                SetReadyState();
            }
            else
            {
                UpdateUI();
            }
        }
        lastUpdateTime = DateTime.Now;
    }

    private void Update()
    {
        // 成長中のタイマー更新（画面表示中）
        if (currentState == PotState.Growing)
        {
            remainingTime -= Time.deltaTime;
            lastUpdateTime = DateTime.Now; // 常に最新時刻を記録

            if (remainingTime <= 0f)
            {
                remainingTime = 0f;
                SetReadyState();
            }
            else
            {
                UpdateUI();
            }
        }
    }

    private void UpdateUI()
    {
        if (statusText != null)
        {
            statusText.text = $"あと {Mathf.CeilToInt(remainingTime)}秒";
        }
    }

    /// <summary>
    /// 鉢を開放状態（空き）にする
    /// </summary>
    public void UnlockPot()
    {
        if (currentState == PotState.Locked)
        {
            currentState = PotState.Empty;
            if (lockOverlay != null) lockOverlay.SetActive(false);
            if (plantImage != null)plantImage.gameObject.SetActive(false);
            if (statusText != null) statusText.text = "空き";
        }
    }

    /// <summary>
    /// 種を植える
    /// </summary>
    public void PlantCrop(CropData crop)
    {
        currentCrop = crop;
        remainingTime = crop.growTimeSeconds;
        currentState = PotState.Growing;
        lastUpdateTime = DateTime.Now;

        if (plantImage != null && crop.growingSprite != null) plantImage.sprite = crop.growingSprite;
        plantImage.gameObject.SetActive(true);
        UpdateUI();
    }

    private void SetReadyState()
    {
        currentState = PotState.Ready;
        if (plantImage != null && currentCrop != null && currentCrop.harvestSprite != null)
        {
            plantImage.sprite = currentCrop.harvestSprite;
        }
        if (statusText != null) statusText.text = "収穫！";
    }

    private void OnClickPot()
    {
        if (currentState == PotState.Ready)
        {
            onHarvestCallback?.Invoke(potIndex);
        }
    }

    public CropData HarvestAndClear()
    {
        CropData harvested = currentCrop;
        currentCrop = null;
        currentState = PotState.Empty;

        if (plantImage != null) plantImage.gameObject.SetActive(false);
        if (statusText != null) statusText.text = "空き";

        return harvested;
    }
}