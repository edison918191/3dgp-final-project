using UnityEngine;

[RequireComponent(typeof(EnemyHealth))]
[RequireComponent(typeof(EnemyAttack))]
[RequireComponent(typeof(EnemyMovement))]
public class DesertExplosionAI : MonoBehaviour
{
    [Header("Detection")]
    [SerializeField] private float detectionRange = 20f;
    [SerializeField] private Transform player;

    [Header("Explosion")]
    [SerializeField] private float explosionRadius = 5f;
    [SerializeField] private float explosionDamage = 50f;
    [SerializeField] private float detonationDistance = 2f;
    [SerializeField] private GameObject explosionEffect;
    [SerializeField] private LayerMask damageLayers;
    [SerializeField] private AudioClip explosionSFX;

    private EnemyHealth enemyHealth;
    private EnemyMovement enemyMovement;
    private EnemyAttack enemyAttack;

    private bool hasTarget;
    private bool hasExploded;

    private void Awake()
    {
        enemyHealth = GetComponent<EnemyHealth>();
        enemyAttack = GetComponent<EnemyAttack>();
        enemyMovement = GetComponent<EnemyMovement>();
    }

    private void Start()
    {
        if (player == null)
        {
            GameObject playerObject =
                GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
                player = playerObject.transform;
        }
    }

    private void OnEnable()
    {
        enemyHealth.OnDied += EnemyHealth_OnDied; 
    }

    private void OnDisable()
    {
        enemyHealth.OnDied -= EnemyHealth_OnDied;   
    }

    private void EnemyHealth_OnDied(GameObject obj)
    {
        Explode(true);
    }

    private void Update()
    {
        if (hasExploded || player == null)
            return;

        DetectPlayer();

        if (!hasTarget)
        {
            enemyMovement.Stop();
            return;
        }

        ChasePlayer();

        CheckDetonationDistance();
    }

    private void DetectPlayer()
    {
        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        hasTarget = distance <= detectionRange;
    }

    private void ChasePlayer()
    {
        enemyMovement.MoveTo(player.position);
    }

    private void CheckDetonationDistance()
    {
        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        if (distance <= detonationDistance)
        {
            Explode();
        }
    }

    public void Explode(bool fromKilling = false)
    {
        if (hasExploded)
            return;

        hasExploded = true;

        enemyMovement.Stop();

        if (explosionEffect != null)
        {
            Instantiate(
                explosionEffect,
                transform.position,
                Quaternion.identity
            );
        }

        if (explosionSFX)
        {
            AudioSource.PlayClipAtPoint(explosionSFX, transform.position);
        }

        DealExplosionDamage();

        if (!fromKilling) Destroy(gameObject);
    }

    private void DealExplosionDamage()
    {
        Collider[] hitColliders = Physics.OverlapSphere(
            transform.position,
            explosionRadius,
            damageLayers
        );

        foreach (Collider hit in hitColliders)
        {
            if (!hit.CompareTag("Player"))
                continue;

            enemyAttack.DealDamage(hit.gameObject, explosionDamage);

            // Replace with your existing Health API.
            // Example:
            // Health health = hit.GetComponent<Health>();
            // if (health != null)
            //     health.TakeDamage(explosionDamage);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);

        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, detonationDistance);
    }
}