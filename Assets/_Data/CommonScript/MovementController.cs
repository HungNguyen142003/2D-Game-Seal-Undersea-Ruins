using UnityEngine;

public class MovementController : HungMonoBehaviour
{
    public PlayerMovement playerMovement;

    private void FixedUpdate()
    {
        if(PlayerManager.Instance != null)
        {
         playerMovement = PlayerManager.Instance.GetCurrentPlayer().GetComponent<PlayerMovement>();
        }
    }

    private Vector2 inputDirection = Vector2.zero;

    public void SetDirectionUp() => inputDirection = Vector2.up;
    public void SetDirectionDown() => inputDirection = Vector2.down;
    public void SetDirectionLeft() => inputDirection = Vector2.left;
    public void SetDirectionRight() => inputDirection = Vector2.right;

    public void StopDirection() => inputDirection = Vector2.zero;

    private void Update()
    {
        if (playerMovement != null)
        {
            playerMovement.SetMovement(inputDirection);
        }
    }
}
