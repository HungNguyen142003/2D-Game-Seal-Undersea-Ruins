using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : HungSingleton<UIManager>
{

    [SerializeField] private TextMeshProUGUI coinText;
    private int totalCoins = 0;

    public void AddCoins(int amount)
    {
        totalCoins += amount;
        UpdateUI();
    }

    private void UpdateUI()
    {
        coinText.text = "" + totalCoins;
    }
}
