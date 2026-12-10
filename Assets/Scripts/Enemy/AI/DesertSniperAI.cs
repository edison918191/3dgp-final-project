using TMPro;
using UnityEngine;

[RequireComponent(typeof(EnemyHealth))]
public class DesertSniperAI : MonoBehaviour
{
    [Header("Detection")]
    [SerializeField] private float detectionRange = 25f;
    [SerializeField] private Transform player;

    [Header("Combat")]
    [SerializeField] private float attackRange = 20f;
    [SerializeField] private float attackCooldown = 3f;
    [SerializeField] private float attackDamage = 10f;
    [SerializeField] private Transform firePoint;
    [SerializeField] private EnemyProjectile projectilePrefab;
    [SerializeField] private AudioSource shootingSound;

    [Header("Aiming")]
    [SerializeField] private Transform aimPivot;
    [SerializeField] private float rotationSpeed = 5f;

    private float nextAttackTime;
    private bool hasTarget;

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

        DetectPlayer();

        if (!hasTarget)
            return;

        AimAtPlayer();

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        if (distance <= attackRange)
        {
            AttackPlayer();
        }
    }

    private void DetectPlayer()
    {
        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        hasTarget = distance <= detectionRange;
    }

    private void AimAtPlayer()
    {
        if (aimPivot == null)
            return;

        Vector3 direction = player.position - aimPivot.position;

        Quaternion targetRotation =
            Quaternion.LookRotation(direction);

        aimPivot.rotation = Quaternion.Slerp(
            aimPivot.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }

    private void AttackPlayer()
    {
        if (Time.time < nextAttackTime)
            return;

        if (projectilePrefab == null || firePoint == null)
            return;

        CharacterController controller =
            player.GetComponent<CharacterController>();

        var targetPosition = player.TransformPoint(controller.center);

        Vector3 direction =
            (targetPosition - firePoint.position).normalized;

        EnemyProjectile projectile = Instantiate(
            projectilePrefab,
            firePoint.position,
            firePoint.rotation
        );

        projectile.Initialize(
            gameObject,
            direction,
            attackDamage
        );

        if (shootingSound) shootingSound.Play();

        nextAttackTime = Time.time + attackCooldown;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}