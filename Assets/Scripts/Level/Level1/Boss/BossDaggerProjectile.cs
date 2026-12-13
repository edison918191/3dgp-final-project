
using UnityEngine;

public class BossDaggerProjectile : MonoBehaviour
{
    [Header("Projectile Settings")]
    [SerializeField] private float speed = 18f;
    [SerializeField] private float damage = 10f;
    [SerializeField] private float lifetime = 5f;

    private GameObject owner;
    private bool hasHit;

    public void Initialize(GameObject attacker, float damageMultiplier = 1f)
    {
        owner = attacker;
        damage *= damageMultiplier;
    }

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        if (hasHit)
            return;

        transform.position +=
            transform.forward * speed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasHit)
            return;

        // Ignore the Boss itself
        if (owner != null &&
            (other.gameObject == owner ||
             other.transform.IsChildOf(owner.transform)))
        {
            return;
        }

        // Check whether the target can take damage
        IDamageable target =
            other.GetComponentInParent<IDamageable>();

        if (target != null)
        {
            hasHit = true;

            target.TakeDamage(damage, owner);

            Destroy(gameObject);
            return;
        }

        // Ignore other triggers
        if (other.isTrigger)
            return;

        // Destroy when hitting walls or the ground
        hasHit = true;
        Destroy(gameObject);
    }
}
