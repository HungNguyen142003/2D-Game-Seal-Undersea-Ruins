using UnityEngine;

public class DoorController : HungMonoBehaviour
{
    public GameObject openDoor;
    private bool isPermanentlyOpen = false;
    public enum DoorMechanism
    {
        SinglePress, 
        HoldToOpen,  
        MultiButton  
    }

    [Header("Door Settings")]
    public DoorMechanism mechanism;
    public GameObject[] requiredButtons; 

    private bool isDoorOpen = false;

    public void Interact(bool isButtonPressed)
    {
        switch (mechanism)
        {
            case DoorMechanism.SinglePress:
                if (!isDoorOpen)
                    OpenDoor();
                break;

            case DoorMechanism.HoldToOpen:
                if (isButtonPressed)
                    OpenDoor();
                else
                    CloseDoor();
                break;

            case DoorMechanism.MultiButton:
                if (!isPermanentlyOpen)
                {
                    if (AreAllButtonsPressed())
                    {
                        OpenDoor();
                        isPermanentlyOpen = true;
                    }
                }
                break;
        }
    }

    private void OpenDoor()
    {
        if (!isDoorOpen)
        {
            isDoorOpen = true;
            gameObject.SetActive(false);
            openDoor.SetActive(true);
        }
    }

    private void CloseDoor()
    {
        if (isDoorOpen && !isPermanentlyOpen)
        {
            isDoorOpen = false;
            gameObject.SetActive(true);
            openDoor.SetActive(false);
        }
    }

    private bool AreAllButtonsPressed()
    {
        foreach (var button in requiredButtons)
        {
            var buttonScript = button.GetComponent<ButtonSystem>();
            if (!buttonScript || !buttonScript.IsPressed)
                return false;
        }
        return true;
    }
}
