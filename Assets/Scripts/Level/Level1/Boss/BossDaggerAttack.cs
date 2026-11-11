
using UnityEngine;

public class BossDaggerAttack : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform throwPoint;
    [SerializeField] private GameObject daggerPrefab;
    [SerializeField] private Animator animator;

    [Header("Attack Settings")]
    [SerializeField] private float aimHeight = 1.2f;

    public void StartDaggerAttack()
    {
        if (player == null || throwPoint == null ||
            daggerPrefab == null || animator == null)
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
            projectile.Initialize(gameObject);
    }
}
