using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public enum State { Normal, WallSlide, Dead }
    public enum JumpType { Normal, WallHop, WallKick }
    public event Action OnDead;

    [SerializeField]
    private PlayerData data;
    
    [SerializeField]
    private Rigidbody2D rb;

    [SerializeField]
    private AudioClip jumpSE;

    [SerializeField]
    private AudioClip hopSE;

    [SerializeField]
    private AudioClip missSE;
    private State currentState = State.Normal;
    private JumpType lastJump = JumpType.Normal;
    private float move;
    private bool isGround;
    private bool isWallTouch;
    private bool canCutJump;
    private bool isStopped;
    private int facing = 1;
    private int wallSide = 1;
    private ContactPoint2D[] contacts = new ContactPoint2D[16];
    public bool IsGround => isGround;
    public int Facing => facing;
    public bool IsWallSlide => currentState == State.WallSlide;
    public JumpType LastJump => lastJump;
    public bool IsDead => currentState == State.Dead;
    void FixedUpdate()
    {
        if (currentState == State.Dead)
        {
            return;
        }

        UpdateContacts();

        bool wallPushing = isWallTouch && Mathf.Abs(move) > 0.1f && (int)Mathf.Sign(move) == wallSide;

        currentState = (!isGround && wallPushing && rb.linearVelocityY <= 0) ? State.WallSlide : State.Normal;

        if (isGround || currentState == State.WallSlide)
        {
            lastJump = JumpType.Normal;
        }

        float target = move * data.moveSpeed;
        float accel = isGround ? data.groundAccel : data.airAccel;
        rb.linearVelocityX = Mathf.MoveTowards(rb.linearVelocityX, target, accel * Time.fixedDeltaTime);

        if (currentState == State.WallSlide)
        {
            SetFacing(-wallSide);   // 壁と反対を向く
            rb.linearVelocityY = Mathf.Max(rb.linearVelocityY, -data.wallSlideSpeed);  // ずり落ちる速度に制限
        }
        else if (Mathf.Abs(move) > 0.1f && lastJump != JumpType.WallHop)
        {
            SetFacing(move > 0 ? 1 : -1);
        }
    }
    private void UpdateContacts()
    {
        isGround = false;
        isWallTouch = false;

        int count = rb.GetContacts(contacts);

        for (int i = 0; i < count; i++)
        {
            Vector2 normal = contacts[i].normal;

            if (normal.y > 0.7f)
            {
                isGround = true;
            }
            else if(Mathf.Abs(normal.x) > 0.7f)
            {
                isWallTouch = true;
                wallSide = normal.x > 0 ? -1 : 1;
            }
        }
    }

    public  void Move(float value)
    {
        move = value;
    }
    public  void Jump()
    {
        if (currentState == State.Dead)
        {
            return;
        }

        if (isGround)
        {
            canCutJump = true;
            rb.linearVelocityY = data.jumpPower;
            lastJump = JumpType.Normal;
            AudioManager.Instance.PlaySE(jumpSE);
        }

        else if (isWallTouch)
        {
            bool towardWall = move * wallSide > 0.1f;   // 壁の方向を押しているか
            canCutJump = !towardWall;

            float powerX = towardWall ? data.wallHopPowerX : data.wallKickPowerX;
            float powerY = towardWall ? data.wallHopPowerY : data.wallKickPowerY;
            if (towardWall)
            {
                AudioManager.Instance.PlaySE(hopSE);
            }
            else
            {
                AudioManager.Instance.PlaySE(jumpSE);
            }
            lastJump = towardWall ? JumpType.WallHop : JumpType.WallKick;

            rb.linearVelocity = new Vector2(-wallSide * powerX, powerY);
            SetFacing(-wallSide);
        }
    }
    public void JumpRelease()
    {
        if (!canCutJump) return;
        canCutJump = false;

        if (rb.linearVelocityY > 0f)
        {
            rb.linearVelocityY *= data.jumpCutRate;
        }
    }

    private void SetFacing(int dir)
    {
        if(dir == facing)
        {
            return;
        }

        facing = dir;

        Vector3 s = transform.localScale;
        s.x = Mathf.Abs(s.x) * dir;
        transform.localScale = s;
    }
    public void StopPhysics()
    {
        isStopped = true;
        move = 0f;
        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Kinematic;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(currentState == State.Dead || isStopped)
        {
            return;
        }

        if(collision.gameObject.CompareTag("Hazard"))
        {
            currentState = State.Dead;
            StopPhysics();
            OnDead?.Invoke();
            AudioManager.Instance.PlaySE(missSE);
        }
    }
}
