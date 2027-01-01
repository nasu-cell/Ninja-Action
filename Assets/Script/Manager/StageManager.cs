using UnityEngine;
using UnityEngine.SceneManagement;
using Cysharp.Threading.Tasks;
using System;

public class StageManager : MonoBehaviour
{
    [SerializeField]
    private PlayerController controller;

    [SerializeField]
    private UIManager uiManager;

    [SerializeField]
    private CameraMove cameraMove;

    [SerializeField]
    private CheckPoint[] savePoints;

    [SerializeField]
    private float deadTime;

    [SerializeField]
    private AudioClip clearSE;
    public event Action OnGameStart;
    public event Action OnGameStop;
    private PlayerController player;
    private PlayerInput input;
    private bool isPlaying;
    private bool isPaused;
    private bool isCleared;
    private int progress;
    public bool IsPlaying => isPlaying;
    void Start()
    {
        progress = GameSession.Instance.SavePointId;
        Respawn(GameSession.Instance.SavePointId);

        uiManager.ProgressUpdate(progress, savePoints.Length);
        uiManager.MissCountUpdate();

        GameStart();
    }
    private void OnDisable()
    {
        player.OnDead -= Dead;
    }
    public void GameStart()
    {
        Time.timeScale = 1;
        isPlaying = true;
        OnGameStart?.Invoke();
        AudioManager.Instance.PlayBGM();
    }
    public void EndPlay()
    {
        isPlaying = false;
        OnGameStop?.Invoke();
    }
    public void Pause()
    {
        if (!isPlaying || isPaused)
        {
            return;
        }

        isPaused = true;
        isPlaying = false;
        Time.timeScale = 0;
        AudioManager.Instance.PauseBGM();
        OnGameStop?.Invoke();
        uiManager.MenuOpen();
    }
    public void Resume()
    {
        if (!isPaused)
        {
            return;
        }

        isPaused = false;
        isPlaying = true;
        Time.timeScale = 1;
        AudioManager.Instance.ResumeBGM();
        OnGameStart?.Invoke();
        uiManager.MenuClose();

    }
    public void BackToTitle()
    {
        Time.timeScale = 1;
        AudioManager.Instance.StopBGM();
        GameSession.Instance.SaveReset();
        SceneManager.LoadScene("titleScene");
    }
    public void GameStartFromStart()
    {
        Time.timeScale = 1;
        GameSession.Instance.SaveReset();
        AudioManager.Instance.StopBGM();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    private void Dead()
    {
        if (isCleared)
        {
            return;
        }
        Restart().Forget();
    }
    private async UniTask Restart()
    {
        EndPlay();
        GameSession.Instance.Miss();
        await UniTask.Delay(TimeSpan.FromSeconds(deadTime), cancellationToken: destroyCancellationToken);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    private void Respawn(int id)
    {
        player = Instantiate(controller, savePoints[id].transform.position, Quaternion.identity);
        input = player.gameObject.GetComponent<PlayerInput>();
        input.SetStageManager(this);
        player.OnDead += Dead;
        cameraMove.SetPlayer(player.gameObject.transform, player.gameObject.GetComponent<Rigidbody2D>());
    }
    public void Progress(int id)
    {
        progress = Mathf.Max(progress, id);
        uiManager.ProgressUpdate(progress, savePoints.Length);
    }
    public void Save(int id)
    {
       Progress(id);
        GameSession.Instance.Save(id);
    }
    public void GameClear()
    {
        if (isCleared)
        {
            return;
        }

        isCleared = true;
        EndPlay();
        player.StopPhysics();
        AudioManager.Instance.StopBGM();
        AudioManager.Instance.PlaySE(clearSE);
        uiManager.GameClearDisplay();
    }
}
