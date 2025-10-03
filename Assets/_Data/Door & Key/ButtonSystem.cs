using UnityEngine;

public class ButtonSystem : HungMonoBehaviour
{
    public Color activeColor = Color.gray;
    public Color inactiveColor = Color.white;
    private Renderer buttonRenderer;
    public bool IsPressed { get; private set; } = false; 

    [Header("Linked Door")]
    public DoorController linkedDoor;

    protected override void Start()
    {
        buttonRenderer = GetComponentInChildren<Renderer>();
        buttonRenderer.material.color = inactiveColor;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            IsPressed = true;
            buttonRenderer.material.color = activeColor;

            if (linkedDoor != null)
                linkedDoor.Interact(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            IsPressed = false;
            buttonRenderer.material.color = inactiveColor;

            if (linkedDoor != null)
                linkedDoor.Interact(false);
        }
    }
}
