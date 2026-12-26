using UnityEngine;

public class SceneBgmPlayer : MonoBehaviour
{
    [Header("このシーンで流すBGM")]
    [SerializeField] private AudioClip sceneBgm;
    [SerializeField] private bool loop = true;
    [SerializeField] private bool stopIfNull = false;

    private void Start()
    {
        if (SoundManager.Instance == null)
        {
            Debug.LogWarning("SoundManager.Instance が見つかりません。");
            return;
        }

        if (sceneBgm != null)
        {
            SoundManager.Instance.PlayBGM(sceneBgm, loop);
        }
        else if (stopIfNull)
        {
            SoundManager.Instance.StopBGM();
        }
    }
}
