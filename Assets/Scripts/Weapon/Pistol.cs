
using UnityEngine;

public class Pistol : WeaponBase
{
    [Header("Pistol Audio")]
    [SerializeField] private AudioClip shootSound;

    protected override void PerformAttack()
    {
        ShootRaycast(damage);

        // 播放手槍射擊音效
        if (audioSource != null && shootSound != null)
        {
            audioSource.PlayOneShot(shootSound);
        }

        Debug.Log($"Pistol Ammo: {currentAmmo}/{magazineSize}");
    }
}
