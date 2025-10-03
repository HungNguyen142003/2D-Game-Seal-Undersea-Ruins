using System.Collections;
using UnityEngine;

public class PlayerController : HungMonoBehaviour
{
    public Transform respawnPoint;
    public float blinkDuration = 1f;
    public float blinkInterval = 0.1f; 
    private SpriteRenderer spriteRenderer;
    private PlayerMovement playerMovement;
    protected override void Start()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        playerMovement = GetComponent<PlayerMovement>();
    }

    public void Die()
    {
        Debug.Log("Player died!");
        playerMovement.SetCanMove(false);
        StartCoroutine(HandleDeathEffect());
    }

    private IEnumerator HandleDeathEffect()
    {
        float elapsed = 0f;
        Color originalColor = spriteRenderer.color;

        while (elapsed < blinkDuration)
        {
            spriteRenderer.color = Color.gray;
            yield return new WaitForSeconds(blinkInterval);
            spriteRenderer.color = originalColor;
            yield return new WaitForSeconds(blinkInterval);

            elapsed += blinkInterval * 2; 
        }

        transform.position = respawnPoint.position;
        spriteRenderer.color = originalColor;
        playerMovement.SetCanMove(true);
    }
}
