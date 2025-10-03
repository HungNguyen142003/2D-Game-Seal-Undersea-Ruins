using UnityEngine;

public class EnemyPatrol : HungMonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public float speed = 2f;

    [SerializeField] private Vector3 targetPosition;
    [SerializeField] private SpriteRenderer spriteRenderer;
    protected override void Start()
    {
        targetPosition = pointA.position;
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPosition) < 0.1f)
        {
            targetPosition = targetPosition == pointA.position ? pointB.position : pointA.position;
        }

        FlipSprite();
    }

    private void FlipSprite()
    {
        if (targetPosition.x < transform.position.x)
        {
            spriteRenderer.flipX = false;
        }
        else
        {
            spriteRenderer.flipX = true;
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<PlayerController>().Die();
        }
    }
}
