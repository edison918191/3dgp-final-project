
using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    public bool DealDamage(GameObject target, float damage)
    {
        if (target == null || damage <= 0f)
            return false;

        PlayerHealth playerHealth =
            target.GetComponentInParent<PlayerHealth>();

        if (playerHealth == null || playerHealth.IsDead)
            return false;

        playerHealth.TakeDamage(damage);

        return true;
    }
}
