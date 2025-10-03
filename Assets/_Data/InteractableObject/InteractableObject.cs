using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
public abstract class InteractableObject : HungMonoBehaviour, IInteractable
{
    [SerializeField] private float interactionRange = 1.5f;
    [SerializeField] private GameObject arrowIndicator;
    public Transform playerMain;

    protected override void Awake()
    {
        base.Awake();
    }
    protected override void Start()
    {
        if (arrowIndicator != null)
        {
            arrowIndicator.SetActive(false);
        }
    }

    private void Update()
    {
        playerMain = PlayerManager.Instance.GetCurrentPlayer();
        if (playerMain == null) return;

        if (IsPlayerInRange())
        {
            if (arrowIndicator != null)
            {
                arrowIndicator.SetActive(true);

                Vector3 aboveObject = new Vector3(transform.position.x, transform.position.y + 0.8f, transform.position.z);
                arrowIndicator.transform.position = aboveObject;
            }
        }
        else
        {
            if (arrowIndicator != null)
            {
                arrowIndicator.SetActive(false);
            }
        }
    }

    public void OnButtonInteract()
    {
        if (IsPlayerInRange())
        {
            Interact();
        }
    }

    public bool IsPlayerInRange()
    {
        return Vector2.Distance(playerMain.position, transform.position) <= interactionRange;
    }

    public abstract void Interact();

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionRange);
    }

}
