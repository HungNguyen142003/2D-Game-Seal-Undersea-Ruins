using System.Collections;
using UnityEngine;

public class PlayerMovement : HungMonoBehaviour
{
    public CharacterType characterType = CharacterType.Normal;
    public float moveSpeed = 2f;
    public Rigidbody2D rb;

    Vector2 movement;
    public Transform lootFollowPoint; 
    private GameObject currentLoot;
    private bool canMove = true;
    private bool isPushing = false;
    private PushableObject currentPushable;
    protected override void LoadComponents()
    {
        this.LoadRigibody();
        base.LoadComponents();
    }


    private void Update()
    {
        if (!canMove || isPushing) return;

        if(movement.x != 0)
        {
            Vector3 scale = transform.localScale;

            scale.x = movement.x > 0 ? 1 : -1;

            transform.localScale = scale;
        }

        if (isPushing && currentPushable != null)
        {
            movement = Vector2.zero;
        }
    }
    private void FixedUpdate()
    {
        if (!canMove || isPushing) return;

        rb.MovePosition(rb.position + movement * moveSpeed * Time.deltaTime);

        if (currentLoot != null)
        {
            currentLoot.transform.position = Vector3.Lerp(
                currentLoot.transform.position,
                lootFollowPoint.position,
                Time.deltaTime * 10f
            );
        }
    }
    public void LoadRigibody()
    {
        if (this.rb != null) return;
        this.rb = GetComponent<Rigidbody2D>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Door") && currentLoot != null)
        {
            Door door = other.GetComponent<Door>();
            Key key = currentLoot.GetComponent<Key>();
            if (door != null && key != null && door.requiredKeyType == key.keyType)
            {
                door.   Unlock();
                Destroy(currentLoot);
                currentLoot = null;
            }
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (characterType == CharacterType.Pusher && collision.gameObject.TryGetComponent(out PushableObject pushable))
        {
            Vector2 collisionDirection = (pushable.transform.position - transform.position).normalized;
            if (Vector2.Dot(movement.normalized, collisionDirection) > 0.8f)
            {
                if (!isPushing)
                {
                    currentPushable = pushable;
                    StartCoroutine(TryPush(pushable, movement));
                }
            }
        }
    }

    private IEnumerator TryPush(PushableObject pushable, Vector2 direction)
    {

        isPushing = true;

        while (isPushing && Vector2.Dot(direction.normalized, (pushable.transform.position - transform.position).normalized) > 0.8f)
        {
            if (direction == Vector2.zero || currentPushable != pushable)
            {
                break;
            }

            pushable.PushOnce(direction);
            yield return new WaitForSeconds(0.2f); 
        }

        isPushing = false;
        currentPushable = null;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject == currentPushable?.gameObject)
        {
            StopAllCoroutines();
            isPushing = false;
            currentPushable = null;
        }
    }
    public void CollectLoot(GameObject loot)
    {
        currentLoot = loot;
        loot.GetComponent<CircleCollider2D>().isTrigger = true;
    }

    public void SetCanMove(bool value)
    {
        canMove = value;
        if (!value)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
        }
        else
        {
            rb.bodyType = RigidbodyType2D.Dynamic;
        }
    }

    public void SetMovement(Vector2 direction)
    {
        movement = direction;
    }

    public void StopMovement()
    {
        movement = Vector2.zero;
    }
}
