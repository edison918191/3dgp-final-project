using UnityEngine;

[CreateAssetMenu(
    fileName = "NewHealingItem",
    menuName = "Shop/Healing Item"
)]
public class HealingShopItem : ShopItem
{
    [Header("Healing")]
    [SerializeField] private float healAmount = 50f;

    public override bool CanPurchase(GameObject buyer)
    {
        PlayerHealth health = buyer.GetComponent<PlayerHealth>();

        if (health == null || health.IsDead)
            return false;

        return true;
    }

    public override bool ApplyPurchase(GameObject buyer)
    {
        PlayerHealth health = buyer.GetComponent<PlayerHealth>();

        if (health == null || health.IsDead)
            return false;

        health.Heal(healAmount);
        return true;
    }
}