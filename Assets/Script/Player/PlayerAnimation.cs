using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private PlayerController controller;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private float apexThreshold = 2f;   // |vy| がこれ以下なら頂点
    [SerializeField] private float landTime = 0.17f;     // 着地アニメの長さ（2コマ ÷ 12fps）

    private string current;
    private bool wasGround;
    private float landTimer;

    void Update()
    {
        string next = SelectState();
        if (next != current)
        {
            animator.Play(next, 0, 0f);   // 状態が変わったときだけ最初から再生
            current = next;
        }
    }

    private string SelectState()
    {
        if (controller.IsDead) return "Player_Defeat";

        float vx = rb.linearVelocityX;
        float vy = rb.linearVelocityY;
        bool ground = controller.IsGround;

        // 着地した瞬間だけ、着地タイマーを始める
        if (ground && !wasGround) landTimer = landTime;
        wasGround = ground;

        if (ground)
        {
            bool moving = Mathf.Abs(vx) > 0.1f;
            if (landTimer > 0f)
            {
                landTimer -= Time.deltaTime;
                if (!moving) return "Player_Land";   // 走り出したら着地アニメは省く
            }
            return moving ? "Player_Run" : "Player_Idle";
        }

        if (controller.IsWallSlide) return "Player_WallSlide";

        switch (controller.LastJump)
        {
            case PlayerController.JumpType.WallHop:
                return vy > 0f ? "Player_WallHopRise" : "Player_WallHopFall";
            case PlayerController.JumpType.WallKick:
                if (vy > apexThreshold) return "Player_WallKick";
                break;   // 頂点以降は普通のジャンプの絵へ
        }

        if (vy > apexThreshold) return "Player_JumpRise";
        if (vy < -apexThreshold) return "Player_JumpFall";
        return "Player_JumpApex";
    }
}