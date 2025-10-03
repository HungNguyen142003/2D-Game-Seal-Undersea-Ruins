using UnityEngine;

public class BreakablePot : InteractableObject
{
    [SerializeField] private int coins = 5;
    [SerializeField] private GameObject coinPrefab;
    [SerializeField] private float spawnRadius = 1.5f;
    [SerializeField] private float minSpawnRadius = 0.5f;
    public override void Interact()
    {
        DropCoins();
        Destroy(gameObject);
    }

    private void DropCoins()
    {
        for (int i = 0; i < coins; i++)
        {
            Vector2 randomDirection = Random.insideUnitCircle.normalized;
            float randomDistance =  Random.Range(minSpawnRadius, spawnRadius);
            Vector2 spawnPosition = (Vector2)transform.position + randomDirection * randomDistance;

            Instantiate(coinPrefab, spawnPosition, Quaternion.identity);
        }
    }
}