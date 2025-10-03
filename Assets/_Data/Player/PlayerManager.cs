using UnityEngine;

public class PlayerManager : HungSingleton<PlayerManager>
{
    [SerializeField] private Transform currentPlayer;
    public Transform GetCurrentPlayer()
    {
        return currentPlayer;
    }

    public void SetCurrentPlayer(Transform player)
    {
        currentPlayer = player;
    }
}
