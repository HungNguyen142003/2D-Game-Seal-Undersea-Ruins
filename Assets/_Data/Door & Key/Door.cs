using UnityEngine;
using UnityEngine.SceneManagement;

public class Door : HungMonoBehaviour
{
    [SerializeField] private GameObject openDoorObject;
    private SpriteRenderer spriteRenderer;
    public string requiredKeyType;
    protected override void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    public void Unlock()
    {
        Debug.Log("Door is now unlocked!");

        if (openDoorObject != null)
        {
            gameObject.SetActive(false);

            openDoorObject.SetActive(true);
        }
        else
        {
            Debug.LogWarning("Open door object not assigned!");
        }
    }
}
