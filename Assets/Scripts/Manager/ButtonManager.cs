using System.Collections.Generic;
using UnityEngine;

public class ButtonManager : MonoBehaviour
{
    [Header("メイン画面用パネルリスト")]
    [SerializeField] private List<GameObject> mainPanelList = new List<GameObject>();

    [Header("サブ画面用パネルリスト")]
    [SerializeField] private List<GameObject> subPanelList = new List<GameObject>();

    // --- メイン画面用の処理 ---
    public void OpenMainPanel(GameObject targetPanel)
    {
        SoundManager.Instance.PlaySE(SoundType.SeType.Click);
        TogglePanelInList(targetPanel, mainPanelList);
    }


    // --- サブ画面用の処理 ---
    public void OpenSubPanel(GameObject targetPanel)
    {
        SoundManager.Instance.PlaySE(SoundType.SeType.Click);
        TogglePanelInList(targetPanel, subPanelList);
    }


    /// <summary>
    /// 指定されたリストの中で、対象のパネルだけを開閉する共通処理
    /// </summary>
    private void TogglePanelInList(GameObject targetPanel, List<GameObject> targetList)
    {
        if (targetPanel == null) return;

        bool isAlreadyActive = targetPanel.activeSelf;

        // 対象リスト内のパネルをすべて非表示にする
        foreach (GameObject panel in targetList)
        {
            if (panel != null)
            {
                panel.SetActive(false);
            }
        }

        // もともと閉じていた場合のみ表示する
        if (!isAlreadyActive)
        {
            targetPanel.SetActive(true);
        }
    }


    // --- すべて閉じる処理（必要に応じて） ---
    public void CloseAllPanels()
    {
        CloseList(mainPanelList);
        CloseList(subPanelList);
    }

    private void CloseList(List<GameObject> targetList)
    {
        foreach (GameObject panel in targetList)
        {
            if (panel != null) panel.SetActive(false);
        }
    }
}