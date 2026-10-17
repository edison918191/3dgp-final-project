using UnityEngine;

[RequireComponent(typeof(EnemyHealth))]
[RequireComponent(typeof(EnemyAttack))]
[RequireComponent(typeof(EnemyMovement))]
public class FactoryMeleeAI: MonoBehaviour
{
    public enum EnemyState
    {
        Idle,
        Chase,
        Attack,
        Cooldown,
        Dead
    }

    [Header("Detection")]
    [SerializeField] private float detectionRange = 10f;
    [SerializeField] private float attackRange = 2f;

    [Header("Obstacle Detection")]
    [SerializeField] private LayerMask obstacleMask;

    [Header("Attack")]
    [SerializeField] private float attackDamage = 10f;
    [SerializeField] private float attackCooldown = 1f;

    [Header("Runtime Status")]
    [SerializeField] private EnemyState currentState = EnemyState.Idle;

    private Transform player;
    private EnemyHealth enemyHealth;
    private EnemyAttack enemyAttack;
    private EnemyMovement enemyMovement;

    private float cooldownEndTime;

    public EnemyState CurrentState => currentState;

    private void Awake()
    {
        enemyHealth = GetComponent<EnemyHealth>();
        enemyAttack = GetComponent<EnemyAttack>();
        enemyMovement = GetComponent<EnemyMovement>();
    }

    private void OnEnable()
    {
        if (enemyHealth != null)
            enemyHealth.OnDied += HandleDeath;
    }

    private void OnDisable()
    {
        if (enemyHealth != null)
            enemyHealth.OnDied -= HandleDeath;
    }

    private void HandleDeath(GameObject attacker)
    {
        ChangeState(EnemyState.Dead);
    }

    private void Start()
    {
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }

    private void Update()
    {
        if (enemyHealth.IsDead)
        {
            ChangeState(EnemyState.Dead);
            return;
        }

        if (player == null)
        {
            ChangeState(EnemyState.Idle);
            return;
        }

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        switch (currentState)
        {
            case EnemyState.Idle:
                UpdateIdle(distance);
                break;

            case EnemyState.Chase:
                UpdateChase(distance);
                break;

            case EnemyState.Attack:
                UpdateAttack();
                break;

            case EnemyState.Cooldown:
                UpdateCooldown(distance);
                break;

            case EnemyState.Dead:
                break;
        }
    }

    private void UpdateIdle(float distance)
    {
        if (distance <= detectionRange)
        {
            ChangeState(EnemyState.Chase);
        }
    }

    private void UpdateChase(float distance)
    {
        if (distance > detectionRange)
        {
            ChangeState(EnemyState.Idle);
            return;
        }

        if (distance <= attackRange && HasLineOfSight())
        {
            ChangeState(EnemyState.Attack);
            return;
        }

        enemyMovement.MoveTo(player.position);
    }

    private void UpdateAttack()
    {
        enemyMovement.Stop();

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        if (distance > attackRange || !HasLineOfSight())
        {
            ChangeState(EnemyState.Chase);
            return;
        }

        bool success = enemyAttack.DealDamage(
            player.gameObject,
            attackDamage
        );

        if (success)
        {
            Debug.Log($"{name}: Attacked Player!");
        }

        cooldownEndTime = Time.time + attackCooldown;

        ChangeState(EnemyState.Cooldown);
    }

    private void UpdateCooldown(float distance)
    {
        enemyMovement.Stop();

        if (Time.time < cooldownEndTime)
            return;

        if (distance > detectionRange)
        {
            ChangeState(EnemyState.Idle);
        }
        else if (distance > attackRange || !HasLineOfSight())
        {
            ChangeState(EnemyState.Chase);
        }
        else
        {
            ChangeState(EnemyState.Attack);
        }
    }

    private void ChangeState(EnemyState newState)
    {
        if (currentState == newState)
            return;

        currentState = newState;

        Debug.Log($"{name}: State -> {currentState}");

        if (newState == EnemyState.Idle ||
            newState == EnemyState.Dead)
        {
            enemyMovement.Stop();
        }
    }

    private bool HasLineOfSight()
    {
        if (player == null)
            return false;

        Vector3 start = transform.position + Vector3.up;
        Vector3 end = player.position + Vector3.up;

        return !Physics.Linecast(
            start,
            end,
            obstacleMask,
            QueryTriggerInteraction.Ignore
        );
    }

    
}