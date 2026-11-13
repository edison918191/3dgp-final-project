
using System.Collections.Generic;
using UnityEngine;

public class ShopController : MonoBehaviour
{
    [Header("Shop Items")]
    [SerializeField] private List<ShopItem> items = new List<ShopItem>();

    [Header("Purchase Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip purchaseSound;

    public IReadOnlyList<ShopItem> Items => items;

    public bool Purchase(GameObject buyer, ShopItem item)
    {
        if (buyer == null || item == null)
            return false;

        // 確認商品屬於這間商店
        if (!items.Contains(item))
        {
            Debug.Log("This item is not sold here.");
            return false;
        }

        PlayerCurrency currency =
            buyer.GetComponent<PlayerCurrency>();

        if (currency == null)
            return false;

        // 檢查商品是否可以購買
        if (!item.CanPurchase(buyer))
        {
            Debug.Log("Cannot purchase: " + item.itemName);
            return false;
        }

        // 嘗試扣款
        if (!currency.TrySpendCoins(item.price))
        {
            Debug.Log("Not enough coins!");
            return false;
        }

        // 發放商品
        if (!item.ApplyPurchase(buyer))
        {
            // 發放失敗，退還 Coins
            currency.AddCoins(item.price);

            Debug.LogWarning("Purchase failed. Coins refunded.");
            return false;
        }

        // 購買成功
        Debug.Log("Purchased: " + item.itemName);

        // 播放購買成功音效
        if (audioSource != null && purchaseSound != null)
        {
            audioSource.PlayOneShot(purchaseSound);
        }

        return true;
    }

    public bool PurchaseByIndex(GameObject buyer, int index)
    {
        if (index < 0 || index >= items.Count)
            return false;

        return Purchase(buyer, items[index]);
    }
}
