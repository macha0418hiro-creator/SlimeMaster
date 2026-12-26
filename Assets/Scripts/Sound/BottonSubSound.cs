using UnityEngine;

public class BottonSubSound : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnClick()
    {
        SoundManager.Instance.PlaySE(SoundType.SeType.Click);
    }
}
