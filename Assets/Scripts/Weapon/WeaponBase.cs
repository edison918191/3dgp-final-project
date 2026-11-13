using System.Collections;
using UnityEngine;

public enum FireMode
{
    SemiAuto,
    FullAuto
}

public abstract class WeaponBase : MonoBehaviour
{
    [Header("Weapon Settings")]
    [SerializeField] protected float damage = 20f;
    [SerializeField] protected float fireInterval = 0.2f;
    [SerializeField] protected float range = 100f;
    [SerializeField] protected FireMode fireMode = FireMode.SemiAuto;

    [Header("Ammo")]
    [SerializeField] protected int magazineSize = 12;
    [SerializeField] protected int currentAmmo = 12;
    [SerializeField] protected int reserveAmmo = 48;
    [SerializeField] protected float reloadTime = 2f;

    [SerializeField] protected bool infiniteAmmo = false;

    [Header("Muzzle Flash")]
    [SerializeField] private ParticleSystem muzzleFlash;

    [Header("Hit Effects")]
    [SerializeField] private ParticleSystem hitEffectPrefab;
    [SerializeField] private float hitEffectLifetime = 2f;

    [Header("Audio")]
    [SerializeField] protected AudioSource audioSource;
    [SerializeField] protected AudioClip reloadSound;

    [Header("Empty Ammo Audio")]
    [SerializeField] protected AudioClip emptyAmmoSound;
    [SerializeField] protected float emptyAmmoSoundCooldown = 0.2f;

    private float nextEmptyAmmoSoundTime;

    protected float nextFireTime;
    protected GameObject owner;
    protected Camera playerCamera;

    private Coroutine reloadCoroutine;
    private bool isReloading;

    public int CurrentAmmo => currentAmmo;
    public int MagazineSize => magazineSize;
    public int ReserveAmmo => reserveAmmo;
    public bool InfiniteAmmo => infiniteAmmo;

    public void AddReserveAmmo(int amount)
    {
        if (amount <= 0)
            return;

        reserveAmmo += amount;

        Debug.Log($"{name}: Added {amount} reserve ammo. Total: {reserveAmmo}");
    }

    public bool IsReloading => isReloading;
    public FireMode FireMode => fireMode;

    
    public virtual void Initialize(GameObject weaponOwner, Camera camera)
    {
        owner = weaponOwner;
        playerCamera = camera;

        currentAmmo = magazineSize;
        isReloading = false;
    }


    
    public virtual void Fire()
    {
        Debug.Log($"WeaponBase.Fire() called: {name}");

        if (isReloading)
        {
            Debug.Log("Cannot fire: Reloading");
            return;
        }

        if (Time.time < nextFireTime)
        {
            Debug.Log("Cannot fire: Fire cooldown");
            return;
        }

        if (currentAmmo <= 0)
        {
            Debug.Log("Cannot fire: Magazine empty");
            return;
        }

        if (playerCamera == null)
        {
            Debug.LogError("Cannot fire: Player Camera is NULL!");
            return;
        }

        Debug.Log("Fire checks passed!");

        nextFireTime = Time.time + fireInterval;
        currentAmmo--;

        if (muzzleFlash != null)
        {
            muzzleFlash.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );

            muzzleFlash.Play();
        }

        PerformAttack();
    }


    protected abstract void PerformAttack();

    
    
    protected void ShootRaycast(float shotDamage)
    {
        if (playerCamera == null)
            return;

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        // 排除 Player Layer，避免射擊命中自己
        int hitMask = ~LayerMask.GetMask("Player");

        if (Physics.Raycast(ray, out RaycastHit hit, range, hitMask))
        {
            Debug.Log("Hit: " + hit.collider.name);

            // 避免命中玩家自己的物件
            if (owner != null &&
                hit.collider.transform.root == owner.transform.root)
            {
                return;
            }

            // 在命中位置產生特效
            if (hitEffectPrefab != null)
            {
                ParticleSystem effect = Instantiate(
                    hitEffectPrefab,
                    hit.point + hit.normal * 0.02f,
                    Quaternion.FromToRotation(
                        Vector3.forward,
                        hit.normal
                    )
                );

                effect.Play();

                Destroy(effect.gameObject, hitEffectLifetime);
            }

            IDamageable target =
                hit.collider.GetComponentInParent<IDamageable>();

            if (target != null)
            {
                float finalDamage = shotDamage;

                if (owner != null)
                {
                    PlayerStats playerStats =
                        owner.GetComponent<PlayerStats>();

                    if (playerStats != null)
                    {
                        finalDamage += playerStats.DamageBonus;
                    }
                }

                target.TakeDamage(finalDamage, owner);

                Debug.Log(
                    $"Weapon Damage: {shotDamage}, " +
                    $"Bonus: {finalDamage - shotDamage}, " +
                    $"Final Damage: {finalDamage}"
                );
            }
        }
    }



    public virtual void Reload()
    {
        if (isReloading)
            return;

        if (currentAmmo >= magazineSize)
            return;

        if (!infiniteAmmo && reserveAmmo <= 0)
        {
            Debug.Log("No reserve ammo!");
            return;
        }

        reloadCoroutine = StartCoroutine(ReloadRoutine());
    }

    private IEnumerator ReloadRoutine()
    {
        isReloading = true;

        Debug.Log($"{name}: Reloading...");

        if (audioSource != null && reloadSound != null)
        {
            audioSource.PlayOneShot(reloadSound);
        }

        yield return new WaitForSeconds(reloadTime);

        
        int ammoNeeded = magazineSize - currentAmmo;

        if (infiniteAmmo)
        {
            currentAmmo = magazineSize;
        }
        else
        {
            int ammoToLoad = Mathf.Min(ammoNeeded, reserveAmmo);

            currentAmmo += ammoToLoad;
            reserveAmmo -= ammoToLoad;
        }


        isReloading = false;
        reloadCoroutine = null;

        Debug.Log($"{name}: Reload Complete! Ammo: {currentAmmo}/{reserveAmmo}");
    }

    public virtual void CancelReload()
    {
        if (!isReloading)
            return;

        if (reloadCoroutine != null)
        {
            StopCoroutine(reloadCoroutine);
            reloadCoroutine = null;
        }

        isReloading = false;

        Debug.Log($"{name}: Reload Cancelled!");
    }

    protected virtual void OnDisable()
    {
        CancelReload();
    }
}