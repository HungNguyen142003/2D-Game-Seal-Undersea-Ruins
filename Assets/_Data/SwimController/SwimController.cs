using UnityEngine;

public class SwimController : MonoBehaviour
{
    public Color swimColor = new Color(0.5f, 0.8f, 1f, 1f);
    public Color normalColor = Color.white;

    private SpriteRenderer playerSpriteRenderer;
    private PlayerMovement player;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerSpriteRenderer = other.GetComponentInChildren<SpriteRenderer>();
            player = other.GetComponent<PlayerMovement>();
            player.moveSpeed = 5f;
            if (playerSpriteRenderer != null)
            {
                playerSpriteRenderer.color = swimColor; 
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (playerSpriteRenderer != null)
            {
                playerSpriteRenderer.color = normalColor;
                player.moveSpeed = 2f;
            }
        }
    }
}
