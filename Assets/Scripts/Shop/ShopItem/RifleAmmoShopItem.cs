
using UnityEngine;

[CreateAssetMenu(
    fileName = "RifleAmmoItem",
    menuName = "Shop/Rifle Ammo"
)]
public class RifleAmmoShopItem : ShopItem
{
    [Header("Ammo Settings")]
    [SerializeField] private int rifleWeaponIndex = 1;
    [SerializeField] private int ammoAmount = 30;

    public override bool CanPurchase(GameObject buyer)
    {
        if (buyer == null || ammoAmount <= 0)
            return false;

        WeaponManager weaponManager =
            buyer.GetComponent<WeaponManager>();

        if (weaponManager == null)
            return false;

        return weaponManager.IsWeaponUnlocked(rifleWeaponIndex);
    }

    public override bool ApplyPurchase(GameObject buyer)
    {
        if (buyer == null)
            return false;

        WeaponManager weaponManager =
            buyer.GetComponent<WeaponManager>();

        if (weaponManager == null)
            return false;

        return weaponManager.AddWeaponAmmo(
            rifleWeaponIndex,
            ammoAmount
        );
    }
}
