using UnityEngine;

public class CheckFlag : MonoBehaviour
{
    [SerializeField]
    private SpriteRenderer spriteRenderer;

    [SerializeField]
    private Sprite notPassSprite;

    [SerializeField]
    private Sprite passedSprite;

    [SerializeField]
    private int id;

    [SerializeField]
    private AudioSource audioSource;

    [SerializeField]
    private AudioClip clip;

    [SerializeField]
    private bool isPassed;
    void Start()
    {
        if(id == GameSession.Instance.SavePointId)
        {
            spriteRenderer.sprite = passedSprite;
            isPassed = true;
        }
        else
        {
            spriteRenderer.sprite = notPassSprite;
            isPassed = false;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && !isPassed)
        {
            spriteRenderer.sprite = passedSprite;
            audioSource.PlayOneShot(clip);
            isPassed = true;
        }
    }
}
