
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class DestroyerController : MonoBehaviour
{
    private enum AttackType
    {
        MachineGun,
        MissileBarrage,
        AreaBombardment
    }

    [Header("Target")]
    [SerializeField] private Transform player;
    [SerializeField] private float detectionRange = 60f;
    [SerializeField] private GameObject deathVFX;

    [Header("Attack Settings")]
    [SerializeField] private float attackCooldown = 3f;
    [SerializeField] private float rotationSpeed = 3f;
    [SerializeField] private Transform aimPivot;
    [SerializeField] private AudioSource shootingSound;

    [Header("Machine Gun")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform[] machineGunFirePoints;
    [SerializeField] private int machineGunShots = 10;
    [SerializeField] private float machineGunInterval = 0.15f;
    [SerializeField] private float machineGunDamage = 10f;

    [Header("Missile Barrage")]
    [SerializeField] private GameObject missilePrefab;
    [SerializeField] private Transform[] missileLaunchPoints;
    [SerializeField] private int missilesPerBarrage = 5;
    [SerializeField] private float missileLaunchInterval = 0.5f;
    [SerializeField] private float missileDamage = 30f;

    [Header("Area Bombardment")]
    [SerializeField] private GameObject warningPrefab;
    [SerializeField] private GameObject bombardmentEffect;
    [SerializeField] private int bombardmentCount = 5;
    [SerializeField] private float bombardmentSpread = 12f;
    [SerializeField] private float bombardmentRadius = 4f;
    [SerializeField] private float bombardmentDamage = 40f;
    [SerializeField] private float warningDuration = 2f;
    [SerializeField] private LayerMask bombardmentHitMask;

    private bool hasTarget;
    private bool isAttacking;

    private float nextAttackTime;

    private void Start()
    {
        if (player == null)
        {
            GameObject playerObject =
                GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
                player = playerObject.transform;
        }
    }

    private void Update()
    {
        if (player == null)
            return;

        //DetectPlayer();

        if (!hasTarget)
            return;

        AimAtPlayer();

        if (isAttacking)
            return;

        if (Time.time >= nextAttackTime)
        {
            StartCoroutine(ExecuteAttack());
        }
    }

    //private void DetectPlayer()
    //{
    //    float distance = Vector3.Distance(
    //        transform.position,
    //        player.position
    //    );

    //    hasTarget = distance <= detectionRange;
    //}

    public void ActivateBoss()
    {
        hasTarget = true;
    }

    public void DeactivateBoss()
    {
        hasTarget = false;
    }

    private void AimAtPlayer()
    {
        if (aimPivot == null)
            return;

        Vector3 direction = player.position - aimPivot.position;

        if (direction.sqrMagnitude < 0.001f)
            return;

        Quaternion targetRotation =
            Quaternion.LookRotation(direction);

        aimPivot.rotation = Quaternion.Slerp(
            aimPivot.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }

    private IEnumerator ExecuteAttack()
    {
        isAttacking = true;

        AttackType attack = (AttackType)Random.Range(0, 3);

        switch (attack)
        {
            case AttackType.MachineGun:
                yield return StartCoroutine(MachineGunAttack());
                break;

            case AttackType.MissileBarrage:
                yield return StartCoroutine(MissileBarrageAttack());
                break;

            case AttackType.AreaBombardment:
                yield return StartCoroutine(AreaBombardmentAttack());
                break;
        }

        nextAttackTime = Time.time + attackCooldown;
        isAttacking = false;
    }

    // ==========================================
    // MACHINE GUN ATTACK
    // ==========================================

    private IEnumerator MachineGunAttack()
    {
        if (projectilePrefab == null ||
            machineGunFirePoints == null ||
            machineGunFirePoints.Length == 0)
            yield break;

        for (int i = 0; i < machineGunShots; i++)
        {
            if (player == null)
                yield break;

            Transform firePoint =
                machineGunFirePoints[i % machineGunFirePoints.Length];

            Vector3 direction =
                (player.position - firePoint.position).normalized;

            GameObject projectile = Instantiate(
                projectilePrefab,
                firePoint.position,
                Quaternion.LookRotation(direction)
            );

            EnemyProjectile projectileScript =
                projectile.GetComponent<EnemyProjectile>();

            if (projectileScript != null)
            {
                projectileScript.Initialize(
                    gameObject,
                    direction,
                    machineGunDamage
                );
            }

            if (shootingSound) shootingSound.Play();

            yield return new WaitForSeconds(machineGunInterval);
        }
    }

    // ==========================================
    // MISSILE BARRAGE ATTACK
    // ==========================================

    private IEnumerator MissileBarrageAttack()
    {
        if (missilePrefab == null ||
            missileLaunchPoints == null ||
            missileLaunchPoints.Length == 0)
            yield break;

        for (int i = 0; i < missilesPerBarrage; i++)
        {
            if (player == null)
                yield break;

            Transform launchPoint =
                missileLaunchPoints[i % missileLaunchPoints.Length];

            GameObject missile = Instantiate(
                missilePrefab,
                launchPoint.position,
                launchPoint.rotation
            );

            EnemyMissile missileScript =
                missile.GetComponent<EnemyMissile>();

            if (missileScript != null)
            {
                missileScript.Initialize(
                    gameObject,
                    player,
                    missileDamage
                );
            }

            if (shootingSound) shootingSound.Play();

            yield return new WaitForSeconds(missileLaunchInterval);
        }
    }

    // ==========================================
    // AREA BOMBARDMENT ATTACK
    // ==========================================

    private IEnumerator AreaBombardmentAttack()
    {
        if (player == null)
            yield break;

        List<Vector3> strikePositions = new List<Vector3>();

        // Select bombardment positions around the player.
        for (int i = 0; i < bombardmentCount; i++)
        {
            Vector2 randomOffset = Random.insideUnitCircle *
                                  bombardmentSpread;

            Vector3 strikePosition = player.position +
                new Vector3(
                    randomOffset.x,
                    0.2f,
                    randomOffset.y
                );

            strikePositions.Add(strikePosition);

            // Display warning indicator.
            if (warningPrefab != null)
            {
                var warningArea = Instantiate(
                    warningPrefab,
                    strikePosition,
                    Quaternion.identity
                );

                Destroy(warningArea, warningDuration);
            }
        }

        // Give the player time to dodge.
        yield return new WaitForSeconds(warningDuration);

        // Detonate all selected positions.
        foreach (Vector3 position in strikePositions)
        {
            if (bombardmentEffect != null)
            {
                var vfx = Instantiate(
                    bombardmentEffect,
                    position,
                    Quaternion.identity
                );
                Destroy(vfx, 5f);
            }

            DealBombardmentDamage(position);
        }
    }

    private void DealBombardmentDamage(Vector3 position)
    {
        Collider[] hitColliders = Physics.OverlapSphere(
            position,
            bombardmentRadius,
            bombardmentHitMask,
            QueryTriggerInteraction.Ignore
        );

        HashSet<IDamageable> damagedTargets =
            new HashSet<IDamageable>();

        foreach (Collider hit in hitColliders)
        {
            // Ignore the boss itself.
            if (hit.transform.root == transform.root)
                continue;

            // Ignore other enemies.
            if (hit.GetComponentInParent<EnemyHealth>() != null)
                continue;

            IDamageable damageable =
                hit.GetComponentInParent<IDamageable>();

            if (damageable == null)
                continue;

            // Prevent multiple hits on the same damageable
            // from different colliders within one strike.
            if (!damagedTargets.Add(damageable))
                continue;

            damageable.TakeDamage(
                bombardmentDamage,
                gameObject
            );
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position,
            detectionRange
        );

        Gizmos.color = Color.red;

        if (machineGunFirePoints != null)
        {
            foreach (Transform point in machineGunFirePoints)
            {
                if (point != null)
                    Gizmos.DrawSphere(point.position, 0.25f);
            }
        }

        Gizmos.color = Color.cyan;

        if (missileLaunchPoints != null)
        {
            foreach (Transform point in missileLaunchPoints)
            {
                if (point != null)
                    Gizmos.DrawSphere(point.position, 0.35f);
            }
        }

        Gizmos.color = Color.magenta;

        if (player != null)
        {
            Gizmos.DrawWireSphere(
                player.position,
                bombardmentSpread
            );
        }
    }

    public void Die()
    {
        player = null;

        var vfx = Instantiate(deathVFX, transform.position, transform.rotation);
        Destroy(vfx, 4f);
    }
}
