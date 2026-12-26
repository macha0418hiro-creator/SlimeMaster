using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SlimeBookManager : MonoBehaviour
{
    [Header("UI参照")]
    [SerializeField] private GameObject bookPanel;          // 図鑑画面のパネル全体
    [SerializeField] private Transform contentParent;       // ScrollView の Content (Grid Layout Group付き)
    [SerializeField] private GameObject slotPrefab;         // 作成したスロットのプレハブ

    [Header("上部：詳細表示エリア")]
    [SerializeField] private GameObject detailViewObject;   // 詳細表示エリアの親オブジェクト（パネルなど）
    [SerializeField] private Image detailIconImage;         // 詳細用イラスト（大きな画像）
    [SerializeField] private TextMeshProUGUI detailNameText; // スライム名
    [SerializeField] private TextMeshProUGUI detailIdText;   // 図鑑番号
    [SerializeField] private TextMeshProUGUI detailDescText; // 説明文
    [SerializeField] private TextMeshProUGUI statsText;      // ステータス表示 (HP, 攻撃力, 防御力など)

    [Header("バトル用スライム設定ボタン")]
    [SerializeField] private Button selectButton;           // 「このスライムに決定」ボタン
    [SerializeField] private TextMeshProUGUI selectButtonText; // ボタン上のテキスト

    [Header("データ")]
    [SerializeField] private List<SlimeForm> allSlimeForms;  // 登録するすべての SlimeForm アセットのリスト

    private SlimeForm currentlySelectedForm;                 // 現在詳細に表示しているスライム

    private void Start()
    {
        // 決定ボタンのイベント登録
        if (selectButton != null)
        {
            selectButton.onClick.RemoveAllListeners();
            selectButton.onClick.AddListener(OnSelectSlimeForBattle);
        }

        // 初期状態で未設定なら、一番IDの小さいスライムをデフォルトセット
        EnsureDefaultPlayerSlime();

        // テスト用：起動時にそのまま図鑑を開いて初期表示する場合はこちらを呼び出します
        OpenBook();
    }

    private void OnEnable()
    {
        if (bookPanel != null && bookPanel.activeSelf)
        {
            RefreshBookList();
        }
    }

    /// <summary>
    /// 初期設定：BattleDataSender に選択データがなければノーマルスライムを初期セット
    /// </summary>
    private void EnsureDefaultPlayerSlime()
    {
        if (allSlimeForms == null || allSlimeForms.Count == 0) return;

        SortFormsList();

        if (BattleDataSender.SelectedSlimeForm == null)
        {
            BattleDataSender.SelectedSlimeForm = allSlimeForms[0];
            Debug.Log($"初期スライムとして [{BattleDataSender.SelectedSlimeForm.formName}] をセットしました。");
        }
    }

    /// <summary>
    /// 図鑑画面を開く
    /// </summary>
    public void OpenBook()
    {
        if (bookPanel != null) bookPanel.SetActive(true);
        if (detailViewObject != null) detailViewObject.SetActive(true);

        RefreshBookList();
    }

    /// <summary>
    /// 図鑑画面を閉じる
    /// </summary>
    public void CloseBook()
    {
        if (bookPanel != null) bookPanel.SetActive(false);
    }

    /// <summary>
    /// リストをID順にソートし、再構築して下部のスクロールビューにスロットを並べる
    /// </summary>
    private void RefreshBookList()
    {
        if (allSlimeForms == null || allSlimeForms.Count == 0)
        {
            Debug.LogWarning("図鑑データ(allSlimeForms)が設定されていません。");
            return;
        }

        SortFormsList();

        // 2. 既存のスロットをクリア
        foreach (Transform child in contentParent)
        {
            Destroy(child.gameObject);
        }

        // 3. 全フォーム分ループしてスロットを生成
        foreach (var form in allSlimeForms)
        {
            GameObject slotObj = Instantiate(slotPrefab, contentParent);
            SlimeBookSlot slot = slotObj.GetComponent<SlimeBookSlot>();

            bool unlocked = IsSlimeUnlocked(form.formId);

            slot.Setup(form, unlocked, OnSlotSelected);
        }

        // 4. 初期選択の決定（すでにセットされているものがあれば優先、無ければ先頭）
        SlimeForm initialForm = allSlimeForms[0];
        if (BattleDataSender.SelectedSlimeForm != null)
        {
            SlimeForm found = allSlimeForms.FirstOrDefault(f => f.formId == BattleDataSender.SelectedSlimeForm.formId);
            if (found != null) initialForm = found;
        }

        OnSlotSelected(initialForm, IsSlimeUnlocked(initialForm.formId));
    }

    /// <summary>
    /// allSlimeForms を ID の数値順にソートする
    /// </summary>
    private void SortFormsList()
    {
        allSlimeForms = allSlimeForms.OrderBy(f => {
            string numOnly = System.Text.RegularExpressions.Regex.Replace(f.formId ?? "", "[^0-9]", "");
            return int.TryParse(numOnly, out int id) ? id : int.MaxValue;
        }).ToList();
    }

    /// <summary>
    /// 下部スロットがクリックされたとき、上部の詳細エリアを更新
    /// </summary>
    private void OnSlotSelected(SlimeForm form, bool isUnlocked)
    {
        currentlySelectedForm = form;

        // 詳細エリア全体を確実にアクティブ化
        if (detailViewObject != null) detailViewObject.SetActive(true);

        if (isUnlocked)
        {
            if (detailIconImage != null)
            {
                detailIconImage.gameObject.SetActive(true);
                detailIconImage.sprite = form.formSprite;
                detailIconImage.color = Color.white;
            }
            if (detailNameText != null) detailNameText.text = form.formName;
            if (detailIdText != null) detailIdText.text = $"No.{form.formId}";
            if (detailDescText != null)
            {
                detailDescText.text = string.IsNullOrEmpty(form.description)
                    ? "説明文が設定されていません。"
                    : form.description;
            }

            // 初期ステータス（Lv.1）と現在ステータス（SlimeLevelManagerのレベル）を表示
            if (statsText != null)
            {
                int initialLevel = 1;

                // SlimeLevelManager から現在のレベルを取得（未配置時のエラー防止にnullチェック）
                int currentLevel = (SlimeLevelManager.Instance != null) ? SlimeLevelManager.Instance.CurrentLevel : 1;

                int baseHp = form.CalculateHp(initialLevel);
                int baseAtk = form.CalculateAttack(initialLevel);
                int baseDef = form.CalculateDefense(initialLevel);

                int curHp = form.CalculateHp(currentLevel);
                int curAtk = form.CalculateAttack(currentLevel);
                int curDef = form.CalculateDefense(currentLevel);

                
                statsText.text = $"Lv.{currentLevel}\n" +
                                 $"HP:{curHp}\n" + 
                                 $"攻:{curAtk}\n" + 
                                 $"防:{curDef}";
                
                
            }

            // 決定ボタンの制御（解放済み）
            if (selectButton != null)
            {
                bool isCurrentlySet = (BattleDataSender.SelectedSlimeForm == form);

                if (isCurrentlySet)
                {
                    selectButton.interactable = false; // すでにセット済みの場合は押せない
                    if (selectButtonText != null) selectButtonText.text = "選択中";
                }
                else
                {
                    selectButton.interactable = true;  // 決定可能
                    if (selectButtonText != null) selectButtonText.text = "決定";
                }
            }
        }
        else
        {
            // 未開放の場合
            if (detailIconImage != null) detailIconImage.gameObject.SetActive(false);
            if (detailNameText != null) detailNameText.text = "？？？？？";
            if (detailIdText != null) detailIdText.text = $"No.{form.formId}";
            if (detailDescText != null) detailDescText.text = "まだ発見されていないスライムです。";
            if (statsText != null) statsText.text = "\nHP: ???\n攻: ???\n防: ???";

            // 未開放の場合は決定ボタンを押せないようにする
            if (selectButton != null)
            {
                selectButton.interactable = false;
                if (selectButtonText != null) selectButtonText.text = "未開放";
            }
        }
    }

    /// <summary>
    /// 「このスライムに決定」ボタンが押された時の処理
    /// </summary>
    private void OnSelectSlimeForBattle()
    {
        if (currentlySelectedForm == null) return;

        if (!IsSlimeUnlocked(currentlySelectedForm.formId))
        {
            Debug.LogWarning("未開放のスライムは選択できません。");
            return;
        }

        BattleDataSender.SelectedSlimeForm = currentlySelectedForm;
        Debug.Log($"バトル用スライムを [{currentlySelectedForm.formName}] に設定しました！");

        // 表示を更新（ボタンの表示を「選択中」に切替）
        OnSlotSelected(currentlySelectedForm, true);
    }

    /// <summary>
    /// セーブデータ等から解放済みかチェックするメソッド
    /// </summary>
    private bool IsSlimeUnlocked(string formId)
    {
        return SlimeBookUnlockManager.IsUnlocked(formId);
    }
}