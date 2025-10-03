using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelManager : MonoBehaviour
{
    [System.Serializable]
    public class Level
    {
        public Button levelButton;
        public int levelId;
        public Image lockImage;
    }

    [SerializeField] private List<Level> levels;

    private void Start()
    {
        int unlockedLevel = GameManager.Instance.UnlockedLevel;

        foreach (Level level in levels)
        {
            if (level.levelId <= unlockedLevel)
            {
                level.levelButton.interactable = true;
                level.levelButton.onClick.AddListener(() => OpenLevel(level.levelId));

                if (level.lockImage != null)
                    level.lockImage.gameObject.SetActive(false);
            }
            else
            {
                level.levelButton.interactable = false;
                if (level.lockImage != null)
                    level.lockImage.gameObject.SetActive(true);
            }
        }
    }

    public void OpenLevel(int levelId)
    {
        string levelName = "Zone_" + levelId;
        UnityEngine.SceneManagement.SceneManager.LoadScene(levelName);
    }
}
