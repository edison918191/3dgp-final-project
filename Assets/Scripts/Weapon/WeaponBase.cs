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

    protected float nextFireTime;
    protected GameObject owner;
    protected Camera playerCamera;

    private Coroutine reloadCoroutine;
    private bool isReloading;

    public int CurrentAmmo => currentAmmo;
    public int MagazineSize => magazineSize;
    public int ReserveAmmo => reserveAmmo;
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
        if (isReloading)
            return;

        if (Time.time < nextFireTime)
            return;

        if (currentAmmo <= 0)
        {
            Debug.Log("Out of ammo!");
            return;
        }

        if (playerCamera == null)
            return;

        nextFireTime = Time.time + fireInterval;
        currentAmmo--;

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

            IDamageable target =
                hit.collider.GetComponentInParent<IDamageable>();

            if (target != null)
            {
                // 額外保護：不允許傷害武器持有者
                if (owner != null &&
                    hit.collider.transform.root == owner.transform.root)
                {
                    return;
                }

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

        if (reserveAmmo <= 0)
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

        yield return new WaitForSeconds(reloadTime);

        int ammoNeeded = magazineSize - currentAmmo;
        int ammoToLoad = Mathf.Min(ammoNeeded, reserveAmmo);

        currentAmmo += ammoToLoad;
        reserveAmmo -= ammoToLoad;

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