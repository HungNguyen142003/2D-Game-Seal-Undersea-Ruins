using UnityEngine;

public class TreasureChest : InteractableObject
{
    [SerializeField] private GameObject loot; 
    private bool isOpened = false;
    public PlayerMovement player;

    private void FixedUpdate()
    {
        player = PlayerManager.Instance.GetCurrentPlayer().GetComponent<PlayerMovement>();
    }

    public override void Interact()
    {
        if (isOpened) return; 

        Debug.Log("Opened the chest!");
        isOpened = true;

        GameObject spawnedLoot = Instantiate(loot, transform.position, Quaternion.identity);

        if (player != null)
        {
            player.CollectLoot(spawnedLoot);
        }
    }
}
