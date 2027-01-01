using UnityEngine;

public class AudioStarter : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        AudioManager.Instance.PlayBGM();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
