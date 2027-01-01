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
        ResetSession();
    }
    public void Save(int id)
    {
        if(id > savePointId)
        {
            savePointId = id;
        }
    }

    public void Miss()
    {
        missCount = Mathf.Min(999, missCount + 1);
    }
    public void ResetSession()
    {
        savePointId = 0;
        missCount = 0;
    }
    public void SaveReset()
    {
        savePointId = 0;
    }
}
