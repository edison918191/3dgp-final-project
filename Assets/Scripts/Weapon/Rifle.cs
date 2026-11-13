
using UnityEngine;

public class Rifle : WeaponBase
{
    [Header("Rifle Audio")]
    [SerializeField] private AudioClip shootSound;

    protected override void PerformAttack()
    {
        ShootRaycast(damage);

        // 播放 Rifle 專屬射擊音效
        if (audioSource != null && shootSound != null)
        {
            audioSource.PlayOneShot(shootSound);
        }

        Debug.Log($"Rifle Ammo: {currentAmmo}/{magazineSize}");
    }
}
