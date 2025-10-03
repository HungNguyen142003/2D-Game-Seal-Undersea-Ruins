using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int UnlockedLevel { get; private set; } = 1;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            UnlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void CompleteLevel(int levelId)
    {
        if (levelId >= UnlockedLevel)
        {
            UnlockedLevel = levelId + 1;
            PlayerPrefs.SetInt("UnlockedLevel", UnlockedLevel);
        }
    }
}
