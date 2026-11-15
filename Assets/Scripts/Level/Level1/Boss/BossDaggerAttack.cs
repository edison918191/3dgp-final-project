
using UnityEngine;

public class BossDaggerAttack : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform throwPoint;
    [SerializeField] private GameObject daggerPrefab;
    [SerializeField] private Animator animator;
    [SerializeField] private BossController bossController;

    [Header("Attack Settings")]
    [SerializeField] private float aimHeight = 1.2f;

    [Header("Phase 2")]
    [SerializeField] private float phase2DamageMultiplier = 1.5f;

    private void Awake()
    {
        if (bossController == null)
        {
            bossController =
                GetComponentInParent<BossController>();
        }
    }

    public void StartDaggerAttack()
    {
        if (player == null || throwPoint == null ||
            daggerPrefab == null || animator == null)
            return;

        if (bossController != null &&
            (bossController.IsInvincible ||
             bossController.CurrentState ==
             BossController.BossState.Dead))
            return;

        animator.SetFloat("Speed", 0f);
        animator.SetTrigger("Throw");
    }

    // Called by Animation Event
    public void ThrowDagger()
    {
        if (player == null || throwPoint == null ||
            daggerPrefab == null)
            return;

        // Prevent throwing during phase transition or death
        if (bossController != null &&
            (bossController.IsInvincible ||
             bossController.CurrentState ==
             BossController.BossState.Dead))
            return;

        Vector3 targetPosition =
            player.position + Vector3.up * aimHeight;

        Vector3 direction =
            targetPosition - throwPoint.position;

        if (direction.sqrMagnitude < 0.001f)
            direction = transform.forward;

        Quaternion rotation =
            Quaternion.LookRotation(direction.normalized);

        GameObject dagger = Instantiate(
            daggerPrefab,
            throwPoint.position,
            rotation
        );

        BossDaggerProjectile projectile =
            dagger.GetComponent<BossDaggerProjectile>();

        if (projectile != null)
        {
            float damageMultiplier = 1f;

            if (bossController != null &&
                bossController.IsPhase2)
            {
                damageMultiplier = phase2DamageMultiplier;
            }

            projectile.Initialize(
                gameObject,
                damageMultiplier
            );
        }
    }
}
