using UnityEngine;

public class EnemyMissile : MonoBehaviour
{
    private enum MissileState
    {
        Launching,
        Diving
    }

    [Header("Missile Settings")]
    [SerializeField] private float launchSpeed = 10f;
    [SerializeField] private float diveSpeed = 20f;
    [SerializeField] private float launchHeight = 15f;
    [SerializeField] private float damage = 30f;
    [SerializeField] private float lifetime = 10f;

    [Header("Dive Trajectory")]
    [SerializeField] private float arcHeight = 8f;

    [Header("Collision Settings")]
    [SerializeField] private float collisionRadius = 0.2f;
    [SerializeField] private LayerMask hitMask;

    private GameObject owner;
    private Transform target;

    private MissileState currentState = MissileState.Launching;

    private Vector3 diveStartPosition;
    private Vector3 diveTargetPosition;
    private Vector3 controlPoint;

    private float initialHeight;
    private float diveDuration;
    private float diveTimer;

    private bool hasHit;

    public void Initialize(
        GameObject missileOwner,
        Transform missileTarget,
        float missileDamage)
    {
        owner = missileOwner;
        target = missileTarget;
        damage = missileDamage;

        target.position = new Vector3(target.position.x, target.position.y + 0.5f, target.position.z);

        initialHeight = transform.position.y;

        currentState = MissileState.Launching;
        hasHit = false;

        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        if (hasHit)
            return;

        switch (currentState)
        {
            case MissileState.Launching:
                LaunchUpward();
                break;

            case MissileState.Diving:
                DiveTowardTarget();
                break;
        }
    }

    private void LaunchUpward()
    {
        float moveDistance = launchSpeed * Time.deltaTime;

        Vector3 direction = Vector3.up;

        if (CheckCollision(direction, moveDistance))
            return;

        transform.position += direction * moveDistance;

        if (transform.position.y >= initialHeight + launchHeight)
        {
            BeginDive();
        }
    }

    private void BeginDive()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        currentState = MissileState.Diving;

        diveStartPosition = transform.position;
        diveTargetPosition = target.position;

        // Calculate the midpoint between launch and target.
        Vector3 midpoint = Vector3.Lerp(
            diveStartPosition,
            diveTargetPosition,
            0.5f
        );

        // Raise the control point to create a curved trajectory.
        controlPoint = midpoint + Vector3.up * arcHeight;

        // Estimate the trajectory duration.
        float distance = Vector3.Distance(
            diveStartPosition,
            diveTargetPosition
        );

        diveDuration = distance / diveSpeed;
        diveTimer = 0f;
    }

    private void DiveTowardTarget()
    {
        diveTimer += Time.deltaTime;

        float t = Mathf.Clamp01(diveTimer / diveDuration);

        // Quadratic Bezier curve.
        Vector3 nextPosition =
            Mathf.Pow(1f - t, 2f) * diveStartPosition +
            2f * (1f - t) * t * controlPoint +
            Mathf.Pow(t, 2f) * diveTargetPosition;

        Vector3 movement = nextPosition - transform.position;
        float moveDistance = movement.magnitude;

        if (moveDistance > 0f)
        {
            Vector3 direction = movement.normalized;

            if (CheckCollision(direction, moveDistance))
                return;

            transform.position = nextPosition;

            // Rotate missile toward its movement direction.
            transform.rotation = Quaternion.LookRotation(
                direction,
                Vector3.up
            );
        }

        if (t >= 1f)
        {
            HandleTargetImpact();
        }
    }

    private void HandleTargetImpact()
    {
        if (hasHit)
            return;

        hasHit = true;

        Collider[] colliders = Physics.OverlapSphere(
            diveTargetPosition,
            collisionRadius,
            hitMask,
            QueryTriggerInteraction.Ignore
        );

        foreach (Collider collider in colliders)
        {
            HandleDamage(collider);
        }

        Destroy(gameObject);
    }

    private bool CheckCollision(Vector3 direction, float distance)
    {
        if (Physics.SphereCast(
            transform.position,
            collisionRadius,
            direction,
            out RaycastHit hit,
            distance,
            hitMask,
            QueryTriggerInteraction.Ignore))
        {
            HandleHit(hit.collider);
            return true;
        }

        return false;
    }

    private void OnTriggerEnter(Collider other)
    {
        HandleHit(other);
    }

    private void HandleHit(Collider other)
    {
        if (hasHit)
            return;

        if (owner != null &&
            other.transform.root == owner.transform.root)
            return;

        if (other.GetComponentInParent<EnemyHealth>() != null)
            return;

        hasHit = true;

        HandleDamage(other);

        Destroy(gameObject);
    }

    private void HandleDamage(Collider other)
    {
        if (owner != null &&
            other.transform.root == owner.transform.root)
            return;

        if (other.GetComponentInParent<EnemyHealth>() != null)
            return;

        IDamageable damageable =
            other.GetComponentInParent<IDamageable>();

        if (damageable != null)
        {
            damageable.TakeDamage(damage, owner);
        }
    }
}
