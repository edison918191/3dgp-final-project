
using UnityEngine;
using TMPro;

public class PlayerCurrencyUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerCurrency playerCurrency;
    [SerializeField] private TMP_Text currencyText;

    private void OnEnable()
    {
        if (playerCurrency == null)
            return;

        playerCurrency.OnCoinsChanged += UpdateCurrency;

        UpdateCurrency(playerCurrency.CurrentCoins);
    }

    private void OnDisable()
    {
        if (playerCurrency != null)
        {
            playerCurrency.OnCoinsChanged -= UpdateCurrency;
        }
    }

    private void Start()
    {
        if (playerCurrency != null)
        {
            UpdateCurrency(playerCurrency.CurrentCoins);
        }
    }

    private void UpdateCurrency(int coins)
    {
        currencyText.text = coins.ToString("N0");
    }
}
