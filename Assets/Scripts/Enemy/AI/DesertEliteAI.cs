using System.Collections;
using UnityEngine;
using UnityEngine.ProBuilder;

public class DesertEliteAI : MonoBehaviour
{
    [Header("Detection")]
    [SerializeField] private Transform player;
    [SerializeField] private float detectionRange = 30f;

    [Header("Missile Attack")]
    [SerializeField] private EnemyMissile missilePrefab;
    [SerializeField] private Transform[] missileLaunchPoints;
    [SerializeField] private int missilesPerBarrage = 3;
    [SerializeField] private float missileLaunchInterval = 0.5f;
    [SerializeField] private float attackDamage = 20f;
    [SerializeField] private float attackCooldown = 5f;
    [SerializeField] private AudioSource shootingSound;

    [Header("Aiming")]
    [SerializeField] private Transform aimPivot;
    [SerializeField] private float rotationSpeed = 3f;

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

        DetectPlayer();

        if (!hasTarget || isAttacking)
            return;

        AimAtPlayer();

        if (Time.time >= nextAttackTime)
        {
            StartCoroutine(LaunchMissileBarrage());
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

        // Keep aiming rotation on the horizontal plane.
        direction.y = 0f;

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

    private IEnumerator LaunchMissileBarrage()
    {
        isAttacking = true;

        for (int i = 0; i < missilesPerBarrage; i++)
        {
            if (!hasTarget || player == null)
                break;

            LaunchMissile(i);

            yield return new WaitForSeconds(missileLaunchInterval);
        }

        nextAttackTime = Time.time + attackCooldown;
        isAttacking = false;
    }

    private void LaunchMissile(int index)
    {
        if (missilePrefab == null || missileLaunchPoints.Length == 0)
            return;

        Transform launchPoint =
            missileLaunchPoints[index % missileLaunchPoints.Length];

        EnemyMissile missle = Instantiate(
            missilePrefab,
            launchPoint.position,
            launchPoint.rotation
        );

        missle.Initialize(
            gameObject,
            player,
            attackDamage
        );

        if (shootingSound) shootingSound.Play();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            transform.position,
            detectionRange
        );

        if (missileLaunchPoints != null)
        {
            Gizmos.color = Color.yellow;

            foreach (Transform point in missileLaunchPoints)
            {
                if (point != null)
                    Gizmos.DrawSphere(point.position, 0.2f);
            }
        }
    }
}
