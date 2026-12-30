using UnityEngine;

public class CheckPoint : MonoBehaviour
{
    public enum Type { Goal, Save, Check}

    [SerializeField]
    private StageManager stageManager;

    [SerializeField]
    private Type type;
    [SerializeField]
    private int id;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if(type == Type.Check)
            {
                stageManager.Progress(id);
            }
            else if (type == Type.Save)
            {
                stageManager.Progress(id);
                GameSession.Instance.Save(id);
            }
            else
            {
                stageManager.Progress(id);
                stageManager.GameClear();
            }
        }
    }
}
