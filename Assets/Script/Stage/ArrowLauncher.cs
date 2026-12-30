using UnityEngine;
using Cysharp.Threading.Tasks;
using System.Threading;
using System;

public class ArrowLauncher : MonoBehaviour
{
    [SerializeField]
    private StageManager stageManager;
    [SerializeField]
    private Animator animator;

    [SerializeField]
    private Rigidbody2D arrow;

    [SerializeField]
    private Transform firePoint;

    [SerializeField]
    private float speed;

    [SerializeField]
    private float interval;

    [SerializeField]
    private float chargeTime;

    [SerializeField]
    private float fireTime;
    private CancellationTokenSource cts;
    private Vector2 direction;

    void Start()
    {
        cts = new CancellationTokenSource();
        direction = (firePoint.position - transform.position).normalized;
        Fire().Forget();
    }
    private async UniTask Fire()
    {
        while (stageManager.IsPlaying)
        {
            animator.Play("Arrow_Launcher_Charge", 0, 0);
            await UniTask.Delay(TimeSpan.FromSeconds(chargeTime), cancellationToken : cts.Token);
            animator.Play("Arrow_Launcher_Fire", 0, 0);
            Rigidbody2D arrowRb = Instantiate(arrow, firePoint.position, Quaternion.FromToRotation(Vector3.right, direction));
            arrowRb.linearVelocity = direction * speed;

            await UniTask.Delay(TimeSpan.FromSeconds(fireTime), cancellationToken: cts.Token);
            animator.Play("Arrow_Launcher_Idle", 0, 0);
            await UniTask.Delay(TimeSpan.FromSeconds(interval), cancellationToken: cts.Token);
        }
    }
    private void OnDestroy()
    {
        cts.Cancel();
        cts.Dispose();
    }
}
