using UnityEngine;

public class Pistol : WeaponBase
{
    protected override void PerformAttack()
    {
        ShootRaycast(damage);

        Debug.Log($"Pistol Ammo: {currentAmmo}/{magazineSize}");
    }
}