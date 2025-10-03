using UnityEngine;

public class PortalController : HungMonoBehaviour
{
    public Transform destination;
    GameObject player;
    public Vector2 exitOffset = new Vector2(1f, 0f);

    private void FixedUpdate()
    {
        player = PlayerManager.Instance.GetCurrentPlayer().gameObject;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (Vector2.Distance(player.transform.position, transform.position) > 0.3f)
            {
                Vector3 adjustedPosition = destination.position + (Vector3)exitOffset;
                player.transform.position = adjustedPosition;
            }
        }
    }
}
