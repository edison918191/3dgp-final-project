using UnityEngine;

public class Rifle : WeaponBase
{
    protected override void PerformAttack()
    {
        ShootRaycast(damage);

        Debug.Log($"Rifle Ammo: {currentAmmo}/{magazineSize}");
    }
}