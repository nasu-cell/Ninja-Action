using UnityEngine;

public class GameSession : MonoBehaviour
{
    private int missCount;
    public int MissCount => missCount;
    private int savePointId;
    public int SavePointId => savePointId;
    public static GameSession Instance { get; private set; }
    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);   
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        Reset();
    }
    public void Save(int id)
    {
        savePointId = id;
    }

    public void Miss()
    {
        missCount = Mathf.Min(99, missCount + 1);
    }
    public void Reset()
    {
        savePointId = 0;
        missCount = 0;
    }
}
