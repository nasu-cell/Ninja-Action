using UnityEngine;

public class Saw : MonoBehaviour
{
    [SerializeField]
    private StageManager stageManager;
    [SerializeField] private Vector2[] points;

    [SerializeField]
    private float speed;
    private Vector2 startPosition;
    private int index = 0;

    void Awake()
    {
        startPosition = transform.position;
    }
    void Update()
    {
        if (stageManager.IsPlaying)
        {
            if (Move())
            {
                if (index == points.Length - 1)
                {
                    index = 0;
                }
                else
                {
                    index++;
                }
            }
        }
    }
    private bool Move()
    {
        Vector2 target = startPosition + points[index];
        Vector2 newPosition = Vector2.MoveTowards(transform.position, target, speed * Time.deltaTime);
        transform.position = newPosition;

        return newPosition == target;
    }
}
