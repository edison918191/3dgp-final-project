
using System.Collections;
using UnityEngine;

public class BossSwordWaveAttack : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject swordWavePrefab;
    [SerializeField] private Animator animator;
    [SerializeField] private BossController bossController;

    [Header("Attack Settings")]
    [SerializeField] private float windupTime = 0.8f;
    [SerializeField] private float aimHeight = 1.2f;

    public bool IsAttacking { get; private set; }

    private Coroutine attackCoroutine;

    private void Awake()
    {
        if (bossController == null)
        {
            bossController =
                GetComponentInParent<BossController>();
        }
    }

    public void StartSwordWave()
    {
        if (IsAttacking ||
            player == null ||
            firePoint == null ||
            swordWavePrefab == null ||
            animator == null)
        {
            return;
        }

        if (bossController != null &&
            (!bossController.IsPhase2 ||
             bossController.IsInvincible ||
             bossController.CurrentState ==
             BossController.BossState.Dead))
        {
            return;
        }

        IsAttacking = true;
        attackCoroutine = StartCoroutine(SwordWaveRoutine());
    }

    private IEnumerator SwordWaveRoutine()
    {
        animator.SetFloat("Speed", 0f);

        // Face the player
        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.001f)
        {
            transform.rotation =
                Quaternion.LookRotation(direction);
        }

        // Play sword slash animation
        animator.SetTrigger("Attack");

        // Wait before releasing sword wave
        yield return new WaitForSeconds(windupTime);

        if (bossController != null &&
            (bossController.IsInvincible ||
             bossController.CurrentState ==
             BossController.BossState.Dead))
        {
            FinishAttack();
            yield break;
        }

        FireSwordWave();

        FinishAttack();
    }

    private void FireSwordWave()
    {
        Vector3 targetPosition =
            player.position + Vector3.up * aimHeight;

        Vector3 direction =
            targetPosition - firePoint.position;

        if (direction.sqrMagnitude < 0.001f)
        {
            direction = transform.forward;
        }

        Quaternion rotation =
            Quaternion.LookRotation(direction.normalized);

        GameObject swordWave = Instantiate(
            swordWavePrefab,
            firePoint.position,
            rotation
        );

        BossSwordWaveProjectile projectile =
            swordWave.GetComponent<BossSwordWaveProjectile>();

        if (projectile != null)
        {
            projectile.Initialize(gameObject);
        }
    }

    private void FinishAttack()
    {
        IsAttacking = false;
        attackCoroutine = null;
    }

    public void CancelSwordWave()
    {
        if (attackCoroutine != null)
        {
            StopCoroutine(attackCoroutine);
            attackCoroutine = null;
        }

        IsAttacking = false;
    }
}
