using UnityEngine;

[CreateAssetMenu(
    fileName = "NewWeaponItem",
    menuName = "Shop/Weapon Item"
)]
public class WeaponShopItem : ShopItem
{
    [Header("Weapon")]
    [SerializeField] private int weaponIndex;

    public override bool CanPurchase(GameObject buyer)
    {
        WeaponManager weaponManager =
            buyer.GetComponent<WeaponManager>();

        if (weaponManager == null)
            return false;

        return !weaponManager.IsWeaponUnlocked(weaponIndex);
    }

    public override bool ApplyPurchase(GameObject buyer)
    {
        WeaponManager weaponManager =
            buyer.GetComponent<WeaponManager>();

        if (weaponManager == null)
            return false;

        return weaponManager.UnlockWeapon(weaponIndex);
    }
}