
using UnityEngine;

public class BossSwordWaveProjectile : MonoBehaviour
{
    [Header("Projectile Settings")]
    [SerializeField] private float speed = 18f;
    [SerializeField] private float damage = 80f;
    [SerializeField] private float maxDistance = 30f;

    private GameObject owner;
    private Vector3 startPosition;
    private bool hasHit;

    public void Initialize(GameObject attacker)
    {
        owner = attacker;
        startPosition = transform.position;
    }

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        if (hasHit)
            return;

        // Move forward
        transform.position +=
            transform.forward * speed * Time.deltaTime;

        // Destroy after reaching maximum distance
        if (Vector3.Distance(
            startPosition,
            transform.position) >= maxDistance)
        {
            Destroy(gameObject);
        }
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
