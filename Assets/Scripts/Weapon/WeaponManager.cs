using System.Collections.Generic;
using UnityEngine;

public class WeaponManager : MonoBehaviour
{
    [Header("All Weapons")]
    [SerializeField] private List<WeaponBase> weapons = new List<WeaponBase>();

    [Header("Starting Weapon")]
    [SerializeField] private int startingWeaponIndex = 0;

    private List<WeaponBase> unlockedWeapons = new List<WeaponBase>();

    private int currentWeaponIndex = -1;
    private WeaponBase currentWeapon;
    private Camera playerCamera;

    public WeaponBase CurrentWeapon => currentWeapon;

    private void Start()
    {
        playerCamera = Camera.main;

        if (playerCamera == null)
        {
            Debug.LogError("WeaponManager: Main Camera not found!");
            return;
        }

        foreach (WeaponBase weapon in weapons)
        {
            if (weapon == null)
                continue;

            weapon.Initialize(gameObject, playerCamera);
            weapon.gameObject.SetActive(false);
        }

        if (startingWeaponIndex >= 0 &&
            startingWeaponIndex < weapons.Count)
        {
            UnlockWeapon(startingWeaponIndex);
        }
    }

    public void Fire()
    {
        currentWeapon?.Fire();
    }

    public void Reload()
    {
        currentWeapon?.Reload();
    }

    public void SwitchWeapon()
    {
        if (unlockedWeapons.Count <= 1)
            return;

        int nextIndex =
            (currentWeaponIndex + 1) % unlockedWeapons.Count;

        EquipWeapon(nextIndex);
    }

    // 解鎖指定武器
    public bool UnlockWeapon(int weaponIndex)
    {
        if (weaponIndex < 0 || weaponIndex >= weapons.Count)
            return false;

        WeaponBase weapon = weapons[weaponIndex];

        if (weapon == null)
            return false;

        if (unlockedWeapons.Contains(weapon))
        {
            Debug.Log("Weapon already unlocked: " + weapon.name);
            return false;
        }

        unlockedWeapons.Add(weapon);

        Debug.Log("Unlocked Weapon: " + weapon.name);

        // 第一次取得武器時自動裝備
        if (currentWeapon == null)
        {
            EquipWeapon(0);
        }

        return true;
    }

    // 裝備已解鎖的武器
    public void EquipWeapon(int index)
    {
        if (index < 0 || index >= unlockedWeapons.Count)
            return;

        WeaponBase nextWeapon = unlockedWeapons[index];

        if (nextWeapon == null || currentWeapon == nextWeapon)
            return;

        if (currentWeapon != null)
        {
            currentWeapon.CancelReload();
            currentWeapon.gameObject.SetActive(false);
        }

        currentWeaponIndex = index;
        currentWeapon = nextWeapon;

        currentWeapon.gameObject.SetActive(true);

        Debug.Log("Equipped: " + currentWeapon.name);
    }

    // 檢查武器是否已解鎖
    public bool IsWeaponUnlocked(int weaponIndex)
    {
        if (weaponIndex < 0 || weaponIndex >= weapons.Count)
            return false;

        WeaponBase weapon = weapons[weaponIndex];

        return weapon != null &&
               unlockedWeapons.Contains(weapon);
    }
}