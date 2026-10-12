using UnityEngine;
using UnityEngine.InputSystem;

public class ShopTester : MonoBehaviour
{
    [SerializeField] private ShopController shop;
    [SerializeField] private GameObject player;

    private void Update()
    {
        if (Keyboard.current == null || shop == null || player == null)
            return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            shop.PurchaseByIndex(player, 0);
        }

        if (Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            shop.PurchaseByIndex(player, 1);
        }
    }
}