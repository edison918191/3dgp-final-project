
using UnityEngine;

public class BossMeleeAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] private Transform attackPoint;
    [SerializeField] private float attackRadius = 1.5f;
    [SerializeField] private float attackDamage = 20f;
    [SerializeField] private float chargeDamage = 40f;
    [SerializeField] private LayerMask playerLayer;

    [Header("Phase 2")]
    [SerializeField] private BossController bossController;
    [SerializeField] private float phase2DamageMultiplier = 1.5f;

    private bool pendingChargeSlash;

    public void PrepareChargeSlash()
    {
        pendingChargeSlash = true;
    }

    public void CancelChargeSlash()
    {
        pendingChargeSlash = false;
    }

    private void Awake()
    {
        if (bossController == null)
        {
            bossController =
                GetComponentInParent<BossController>();
        }
    }

    // Called by Animation Event
    public void DealDamage()
    {
        if (bossController != null &&
            bossController.CurrentState ==
            BossController.BossState.SwordWaveAttack)
        {
            return;
        }

        if (bossController != null &&
            (bossController.IsInvincible ||
             bossController.CurrentState ==
             BossController.BossState.Dead))
        {
            return;
        }

        Debug.Log("Boss Sword Slash: DealDamage called!");

        if (attackPoint == null)
        {
            Debug.LogError("AttackPoint is NULL!");
            return;
        }

        Collider[] hits = Physics.OverlapSphere(
            attackPoint.position,
            attackRadius,
            playerLayer
        );

        Debug.Log("Detected Colliders: " + hits.Length);

        foreach (Collider hit in hits)
        {
            Debug.Log("Hit Object: " + hit.name);

            IDamageable target =
                hit.GetComponentInParent<IDamageable>();

            if (target != null)
            {
                Debug.Log("Found IDamageable! Applying damage.");

                Debug.Log(
                    $"Attack State: {bossController?.CurrentState}, " +
                    $"Normal Damage: {attackDamage}, " +
                    $"Charge Damage: {chargeDamage}"
                );

                float finalDamage = pendingChargeSlash
                    ? chargeDamage
                    : attackDamage;

                if (bossController != null &&
                    bossController.IsPhase2)
                {
                    finalDamage *= phase2DamageMultiplier;
                }

                Debug.Log(
                    $"Pending Charge: {pendingChargeSlash}, " +
                    $"Final Damage: {finalDamage}"
                );

                // Consume charge damage flag
                pendingChargeSlash = false;

                target.TakeDamage(finalDamage, gameObject);

                break;
            }
            else
            {
                Debug.LogWarning(
                    "IDamageable not found on " + hit.name
                );
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null)
            return;

        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            attackPoint.position,
            attackRadius
        );
    }
}
