
using UnityEngine;
using TMPro;

public class PlayerWeaponUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private WeaponManager weaponManager;
    [SerializeField] private TMP_Text weaponNameText;
    [SerializeField] private TMP_Text ammoText;

    private WeaponBase lastWeapon;
    private int lastCurrentAmmo = -1;
    private int lastReserveAmmo = -1;
    private bool lastInfiniteAmmo;

    private void Update()
    {
        if (weaponManager == null)
            return;

        WeaponBase weapon = weaponManager.CurrentWeapon;

        if (weapon == null)
        {
            weaponNameText.text = "NO WEAPON";
            ammoText.text = "-- / --";
            return;
        }

        if (weapon != lastWeapon)
        {
            lastWeapon = weapon;
            weaponNameText.text = weapon.name;

            lastCurrentAmmo = -1;
            lastReserveAmmo = -1;
            lastInfiniteAmmo = !weapon.InfiniteAmmo;
        }

        if (weapon.CurrentAmmo != lastCurrentAmmo ||
            weapon.ReserveAmmo != lastReserveAmmo ||
            weapon.InfiniteAmmo != lastInfiniteAmmo)
        {
            lastCurrentAmmo = weapon.CurrentAmmo;
            lastReserveAmmo = weapon.ReserveAmmo;
            lastInfiniteAmmo = weapon.InfiniteAmmo;

            string reserveAmmoText = weapon.InfiniteAmmo
                ? "∞"
                : weapon.ReserveAmmo.ToString();

            ammoText.text =
                $"{weapon.CurrentAmmo} / {reserveAmmoText}";
        }
    }
}
