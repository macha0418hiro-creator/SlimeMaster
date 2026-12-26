using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChangeManager : MonoBehaviour
{
    [Header("遷移先シーン")]
    [SerializeField] private string SceneName;

    public void SceneChange()
    {
        SoundManager.Instance.PlaySE(SoundType.SeType.Click);
        SceneManager.LoadScene(SceneName);
    }
}
