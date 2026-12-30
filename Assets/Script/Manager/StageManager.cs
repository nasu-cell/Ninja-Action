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
    private PlayerController player;
    private bool isPlaying = true;
    public bool IsPlaying => isPlaying;
    private int progress;
    void Start()
    {
        progress = GameSession.Instance.SavePointId;
        Respawn(GameSession.Instance.SavePointId);
        Progress(GameSession.Instance.SavePointId);
        uiManager.MissCountUpdate();
    }
    private void OnEnable()
    {
        
    }
    private void OnDisable()
    {
        player.OnDead -= Dead;
    }
    private void Dead()
    {
        Restart().Forget();
    }
    private async UniTask Restart()
    {
        isPlaying = false;
        GameSession.Instance.Miss();
        await UniTask.Delay(TimeSpan.FromSeconds(deadTime));
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    private void Respawn(int id)
    {
        player = Instantiate(controller, savePoints[id].transform.position, transform.rotation);
        player.OnDead += Dead;
        cameraMove.SetPlayer(player.gameObject.transform, player.gameObject.GetComponent<Rigidbody2D>());
    }
    public void Progress(int id)
    {
        progress = Mathf.Max(progress, id);
        uiManager.ProgressUpdate(progress, savePoints.Length);
    }
    public void GameClear()
    {
        isPlaying=false;
        uiManager.GameClearDisplay();
    }
}
