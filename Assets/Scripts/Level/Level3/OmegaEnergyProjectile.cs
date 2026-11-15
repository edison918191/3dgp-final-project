using System;
using UnityEngine;

public class OmegaEnergyProjectile : MonoBehaviour
{
    private GameObject owner;
    private Vector3 direction;
    private float damage;
    private float speed;
    private float maxDistance;
    private float collisionRadius;
    private float traveledDistance;

    public void Initialize(
        GameObject projectileOwner,
        Vector3 shootDirection,
        float projectileDamage,
        float projectileSpeed,
        float projectileRange,
        float hitRadius)
    {
        owner = projectileOwner;
        direction = shootDirection.normalized;
        damage = projectileDamage;
        speed = projectileSpeed;
        maxDistance = projectileRange;
        collisionRadius = hitRadius;
    }

    private void Update()
    {
        float step = speed * Time.deltaTime;
        RaycastHit[] hits = Physics.SphereCastAll(
            transform.position,
            collisionRadius,
            direction,
            step,
            ~0,
            QueryTriggerInteraction.Ignore);

        Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
        foreach (RaycastHit hit in hits)
        {
            if (owner != null && hit.transform.root == owner.transform.root)
                continue;

            PlayerHealth playerHealth = hit.collider.GetComponentInParent<PlayerHealth>();
            if (playerHealth != null)
                playerHealth.TakeDamage(damage);

            Destroy(gameObject);
            return;
        }

        transform.position += direction * step;
        traveledDistance += step;
        if (traveledDistance >= maxDistance)
            Destroy(gameObject);
    }
}
