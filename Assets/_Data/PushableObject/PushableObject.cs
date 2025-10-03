using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PushableObject : HungMonoBehaviour
{
    private Rigidbody2D rb;
    public float pushDistance = 1f;
    public float pushSpeed = 2f;
    private bool isMoving = false;
    private int blockCount = 0;
    protected override void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void PushOnce(Vector2 direction)
    {
        if (isMoving || blockCount > 0) return;
        StartCoroutine(MoveByDistance(direction));
    }

    private IEnumerator MoveByDistance(Vector2 direction)
    {
        isMoving = true;
        float movedDistance = 0f;

        while (movedDistance < pushDistance)
        {
            if (blockCount > 0) break;
            float remainingDistance = pushDistance - movedDistance;
            float dynamicSpeed = Mathf.Min(pushSpeed * Time.fixedDeltaTime, remainingDistance);
                
            Vector2 moveStep = direction.normalized * dynamicSpeed;
            rb.MovePosition(rb.position + moveStep);

            movedDistance += moveStep.magnitude;
            yield return new WaitForFixedUpdate();
        }

        isMoving = false;
        rb.linearVelocity = Vector2.zero;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Wall"))
        {
            blockCount++;
            rb.linearVelocity = Vector2.zero;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Wall"))
        {
            blockCount = Mathf.Max(0, blockCount - 1);
        }
    }

}
