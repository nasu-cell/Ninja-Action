using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField]
    private AudioSource bgmSource;

    [SerializeField]
    private AudioSource seSource;
    public static AudioManager Instance { get; private set; }
    private bool isBgmPaused;
    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    public void PlayBGM()
    {
        if (bgmSource.isPlaying || isBgmPaused)
        {
            return;
        }
        bgmSource.Play();
    }
    public void StopBGM()
    {
        isBgmPaused = false;
        bgmSource.Stop();
    }
    public void PauseBGM()
    {
        if (!bgmSource.isPlaying)
        {
            return;
        }
        isBgmPaused = true;
        bgmSource.Pause();
    }
    public void ResumeBGM()
    {
        if (!isBgmPaused)
        {
            return;
        }
        isBgmPaused = false;
        bgmSource.UnPause();
    }
    public void PlaySE(AudioClip seClip)
    {
        seSource.PlayOneShot(seClip);
    }
}
