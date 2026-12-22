using TMPro;
using UnityEngine;

// Soma as moedas que o jogador pegou e mostra na tela
public class ItemManager : MonoBehaviour
{
    public static ItemManager Instance;

    public int coins;
    public TextMeshProUGUI uiTextCoins;

    private void Awake()
    {
        // Singleton: garante que so existe um ItemManager
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        coins = 0;
        UpdateUI();
    }

    public void AddCoins(int amount = 1)
    {
        coins += amount;
        UpdateUI();
    }

    private void UpdateUI()
    {
        uiTextCoins.text = "Moedas: " + coins;
    }
}
