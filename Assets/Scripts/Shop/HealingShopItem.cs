using UnityEngine;

[CreateAssetMenu(
    fileName = "NewHealingItem",
    menuName = "Shop/Healing Item"
)]
public class HealingShopItem : ShopItem
{
    public override bool CanPurchase(GameObject buyer)
    {
        PlayerHealth health = buyer.GetComponent<PlayerHealth>();
        PlayerMedkitInventory inventory =
            buyer.GetComponent<PlayerMedkitInventory>();

        return health != null &&
               !health.IsDead &&
               inventory != null &&
               inventory.CurrentMedkits < int.MaxValue;
    }

    public override bool ApplyPurchase(GameObject buyer)
    {
        if (!CanPurchase(buyer))
            return false;

        PlayerMedkitInventory inventory =
            buyer.GetComponent<PlayerMedkitInventory>();

        return inventory.AddMedkit();
    }
}