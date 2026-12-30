using UnityEngine;

public class Arrow : MonoBehaviour
{
    [SerializeField]
    private float remainTime;
    private void Start()
    {
        Destroy(gameObject, remainTime);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Destroy(gameObject);
    }
}
