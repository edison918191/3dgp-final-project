
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerCurrency))]
public class PlayerCurrencyTester : MonoBehaviour
{
    private PlayerCurrency playerCurrency;

    private void Awake()
    {
        playerCurrency = GetComponent<PlayerCurrency>();
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        // 按 C：獲得 50 Coins
        if (Keyboard.current.cKey.wasPressedThisFrame)
        {
            playerCurrency.AddCoins(50);
        }

        // 按 B：模擬購買 80 Coins 的武器
        if (Keyboard.current.bKey.wasPressedThisFrame)
        {
            bool success = playerCurrency.TrySpendCoins(80);

            if (success)
            {
                Debug.Log("Weapon purchased successfully!");
            }
            else
            {
                Debug.Log("Weapon purchase failed!");
            }
        }
    }
}
