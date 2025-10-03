using UnityEngine.SceneManagement;
using UnityEngine;

public class PauseMenu : HungMonoBehaviour
{
    public GameObject pauseMenu;

    public void Pause()
    {
        pauseMenu.SetActive(true);
        Time.timeScale = 0;
    }

    public void Home()
    {
        SceneManager.LoadScene("Menu");
        Destroy(UIManager.Instance.gameObject);
        Time.timeScale = 1;
    }

    public void Resume()
    {
        pauseMenu.SetActive(false);
        Time.timeScale = 1;
    }

    public void Restart()
    {

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Destroy(UIManager.Instance.gameObject);
        Time.timeScale = 1;
    }
}

