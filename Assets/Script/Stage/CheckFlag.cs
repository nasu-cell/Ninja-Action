using UnityEngine;
using UnityEngine.UI;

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
    void Start()
    {
        if(id == GameSession.Instance.SavePointId)
        {
            spriteRenderer.sprite = passedSprite;
        }
        else
        {
            spriteRenderer.sprite = notPassSprite;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            spriteRenderer.sprite = passedSprite;
        }
    }
}
