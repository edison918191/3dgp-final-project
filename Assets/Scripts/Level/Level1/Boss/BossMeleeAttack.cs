using UnityEngine;

public class BossMeleeAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] private Transform attackPoint;
    [SerializeField] private float attackRadius = 1.5f;
    [SerializeField] private float attackDamage = 20f;
    [SerializeField] private LayerMask playerLayer;

    // Called by Animation Event
    public void DealDamage()
    {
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

                target.TakeDamage(attackDamage, gameObject);
                break;
            }
            else
            {
                Debug.LogWarning("IDamageable not found on " + hit.name);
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