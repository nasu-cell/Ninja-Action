using UnityEngine;

public class CameraMove : MonoBehaviour
{
    [SerializeField]
    private Camera cam;

    //カメラの移動に関するもの

    [SerializeField]
    private Vector2 offSet;

    [SerializeField]
    private float edgeLeft;

    [SerializeField]
    private float edgeRight;

    [SerializeField]
    private float edgeUp;

    [SerializeField]
    private float edgeDown;

    [SerializeField]
    private float smoothTime;
    private Vector3 cameraVelocity;

    //カメラの先読みに必要なもの

    [SerializeField]
    private float lookAheadSmoothTime;

    [SerializeField]
    private float lookAheadFactor;

    [SerializeField]
    private float maxLookAhead;
    private Transform player;
    private Rigidbody2D playerRb;
    private float currentLookAhead = 0f;
    private float lookAheadVelocity;
    private float halfHeight;
    private float halfWidth;
    public void SetPlayer(Transform tr, Rigidbody2D rb)
    {
        player = tr;
        playerRb = rb;

        halfHeight = cam.orthographicSize;
        halfWidth = cam.orthographicSize * cam.aspect;
        float targetX = Mathf.Clamp(player.position.x + offSet.x, edgeLeft + halfWidth, edgeRight - halfWidth);
        float targetY = Mathf.Clamp(player.position.y + offSet.y, edgeDown + halfHeight, edgeUp - halfHeight);
        Vector3 target = new Vector3(targetX, targetY, transform.position.z);
        transform.position = target;
    }
    void LateUpdate()
    {
        halfHeight = cam.orthographicSize;
        halfWidth = cam.orthographicSize * cam.aspect;

        float targetLookAhead = Mathf.Clamp(playerRb.linearVelocityX * lookAheadFactor, -maxLookAhead, maxLookAhead);
        currentLookAhead = Mathf.SmoothDamp(currentLookAhead, targetLookAhead, ref lookAheadVelocity, lookAheadSmoothTime);

        float targetX = Mathf.Clamp(player.position.x + offSet.x + currentLookAhead, edgeLeft + halfWidth, edgeRight - halfWidth);
        float targetY = Mathf.Clamp(player.position.y + offSet.y, edgeDown + halfHeight, edgeUp - halfHeight);
        Vector3 target = new Vector3(targetX, targetY, transform.position.z);
        transform.position = Vector3.SmoothDamp(transform.position, target, ref cameraVelocity, smoothTime);
    }

    
}
