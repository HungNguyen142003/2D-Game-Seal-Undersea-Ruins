using System.Collections;
using UnityEngine;

public class CoinController : HungMonoBehaviour
{
    [SerializeField] private int coinValue = 1; 
    [SerializeField] private float attractSpeed = 7f; 
    [SerializeField] private float attractRange = 2f;
    [SerializeField] private float delayBeforeAttract = 0.3f;
    [SerializeField] private PhysicsMaterial2D bounceMaterial;

    private Transform player;
    [SerializeField] private Rigidbody2D rb;
    private bool isAttracting = false;
    private bool canAttract = false;

    protected override void Start()
    {
        rb = transform.GetComponentInChildren<Rigidbody2D>();
        transform.GetComponentInChildren<CircleCollider2D>().sharedMaterial = bounceMaterial;
        StartCoroutine(DelayAttract());
    }

    private void Update()
    {
        player = PlayerManager.Instance.GetCurrentPlayer();
        if (!canAttract) return;
        if (!isAttracting && Vector2.Distance(transform.position, player.position) <= attractRange)
        {
            isAttracting = true;
            rb.isKinematic = true;
        }

        if (isAttracting)
        {
            transform.position = Vector2.MoveTowards(transform.position, player.position, attractSpeed * Time.deltaTime);

            if (Vector2.Distance(transform.position, player.position) < 0.1f)
            {
                Collect();
            }
        }
    }

    private IEnumerator DelayAttract()
    {
        yield return new WaitForSeconds(delayBeforeAttract);

        canAttract = true;
    }

    private void Collect()
    {
        UIManager.Instance.AddCoins(coinValue);
        Destroy(gameObject);
    }
}
