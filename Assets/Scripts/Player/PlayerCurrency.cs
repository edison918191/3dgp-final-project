
using System;
using UnityEngine;

public class PlayerCurrency : MonoBehaviour
{
    [Header("Currency Settings")]
    [SerializeField] private int startingCoins = 0;

    [Header("Runtime Status")]
    [SerializeField] private int currentCoins;

    public int CurrentCoins => currentCoins;

    public event Action<int> OnCoinsChanged;

    private void Awake()
    {
        startingCoins = Mathf.Max(0, startingCoins);
        currentCoins = startingCoins;
    }

    public void AddCoins(int amount)
    {
        if (amount <= 0)
            return;

        // 避免超過 int 最大值
        currentCoins = (int)Mathf.Min(
            (long)currentCoins + amount,
            int.MaxValue
        );

        Debug.Log($"Gained {amount} Coins. Total: {currentCoins}");

        OnCoinsChanged?.Invoke(currentCoins);
    }

    public bool CanAfford(int amount)
    {
        return amount >= 0 && currentCoins >= amount;
    }

    public bool TrySpendCoins(int amount)
    {
        if (amount < 0 || !CanAfford(amount))
        {
            Debug.Log("Not enough Coins!");
            return false;
        }

        currentCoins -= amount;

        Debug.Log($"Spent {amount} Coins. Remaining: {currentCoins}");

        OnCoinsChanged?.Invoke(currentCoins);

        return true;
    }
}
