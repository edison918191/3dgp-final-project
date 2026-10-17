using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    [Header("Projectile Settings")]
    [SerializeField] private float speed = 12f;
    [SerializeField] private float damage = 10f;
    [SerializeField] private float lifetime = 5f;

    [Header("Collision Settings")]
    [SerializeField] private float collisionRadius = 0.1f;
    [SerializeField] private LayerMask hitMask;

    private GameObject owner;
    private Vector3 direction;
    private bool hasHit;

    public void Initialize(
        GameObject projectileOwner,
        Vector3 shootDirection,
        float projectileDamage)
    {
        owner = projectileOwner;
        direction = shootDirection.normalized;
        damage = projectileDamage;
        hasHit = false;

        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        if (hasHit)
            return;

        float moveDistance = speed * Time.deltaTime;

        // 檢查這一幀的移動路徑
        if (Physics.SphereCast(
            transform.position,
            collisionRadius,
            direction,
            out RaycastHit hit,
            moveDistance,
            hitMask,
            QueryTriggerInteraction.Ignore))
        {
            HandleHit(hit.collider);
            return;
        }

        // 沒有碰撞才移動
        transform.position += direction * moveDistance;
    }

    private void OnTriggerEnter(Collider other)
    {
        HandleHit(other);
    }

    private void HandleHit(Collider other)
    {
        if (hasHit)
            return;

        // 忽略發射者
        if (owner != null &&
            other.transform.root == owner.transform.root)
            return;

        // 忽略其他敵人
        if (other.GetComponentInParent<EnemyHealth>() != null)
            return;

        hasHit = true;

        IDamageable target =
            other.GetComponentInParent<IDamageable>();

        if (target != null)
        {
            target.TakeDamage(damage, owner);
        }

        Destroy(gameObject);
    }
}