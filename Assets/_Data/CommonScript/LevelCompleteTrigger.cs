using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelCompleteTrigger : MonoBehaviour
{
    [SerializeField] private int currentLevelId;

    private void OnTriggerEnter2D(Collider2D coll)
    {
        if (coll.CompareTag("Player"))
        {
            OnLevelComplete();
        }
    }

    private void OnLevelComplete()
    {
        Debug.Log("Level completed!");

        GameManager.Instance.CompleteLevel(currentLevelId);

        SceneManager.LoadScene("Menu");
        Destroy(UIManager.Instance.gameObject);
    }
}
