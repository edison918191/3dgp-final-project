
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(EnemyHealth))]
[RequireComponent(typeof(EnemyMovement))]
[RequireComponent(typeof(NavMeshAgent))]
public class FactoryEliteAI : MonoBehaviour
{
    public enum EnemyState
    {
        Idle,
        Chase,
        Charge,
        Dash,
        Recovery,
        Dead
    }

    [Header("Detection")]
    [SerializeField] private float detectionRange = 15f;
    [SerializeField] private float dashRange = 8f;
    [SerializeField] private LayerMask obstacleMask;

    [Header("Dash Attack")]
    [SerializeField] private float dashCooldown = 5f;
    [SerializeField] private float chargeDuration = 1f;
    [SerializeField] private float dashSpeed = 15f;
    [SerializeField] private float dashDuration = 0.5f;
    [SerializeField] private float dashDamage = 20f;
    [SerializeField] private float hitRadius = 0.8f;
    [SerializeField] private float recoveryDuration = 1f;

    [Header("Runtime Status")]
    [SerializeField] private EnemyState currentState = EnemyState.Idle;

    private Transform player;
    private EnemyHealth enemyHealth;
    private EnemyMovement enemyMovement;
    private NavMeshAgent agent;

    private float stateEndTime;
    private float nextDashTime;
    private Vector3 dashDirection;
    private bool hasHitPlayer;

    public EnemyState CurrentState => currentState;

    private void Awake()
    {
        enemyHealth = GetComponent<EnemyHealth>();
        enemyMovement = GetComponent<EnemyMovement>();
        agent = GetComponent<NavMeshAgent>();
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

    private void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
            player = playerObject.transform;

        nextDashTime = Time.time + dashCooldown;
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

        float distance = Vector3.Distance(transform.position, player.position);

        switch (currentState)
        {
            case EnemyState.Idle:
                UpdateIdle(distance);
                break;

            case EnemyState.Chase:
                UpdateChase(distance);
                break;

            case EnemyState.Charge:
                UpdateCharge();
                break;

            case EnemyState.Dash:
                UpdateDash();
                break;

            case EnemyState.Recovery:
                UpdateRecovery();
                break;

            case EnemyState.Dead:
                break;
        }
    }

    private void UpdateIdle(float distance)
    {
        if (distance <= detectionRange)
            ChangeState(EnemyState.Chase);
    }

    private void UpdateChase(float distance)
    {
        if (distance > detectionRange)
        {
            ChangeState(EnemyState.Idle);
            return;
        }

        if (distance <= dashRange &&
            Time.time >= nextDashTime &&
            HasLineOfSight())
        {
            ChangeState(EnemyState.Charge);
            return;
        }

        enemyMovement.MoveTo(player.position);
    }

    private void UpdateCharge()
    {
        enemyMovement.Stop();

        if (Time.time >= stateEndTime)
            ChangeState(EnemyState.Dash);
    }

    private void UpdateDash()
    {
        float step = dashSpeed * Time.deltaTime;

        // Use NavMesh to prevent the enemy from passing through walls.
        if (NavMesh.Raycast(
            transform.position,
            transform.position + dashDirection * step,
            out NavMeshHit navHit,
            NavMesh.AllAreas))
        {
            transform.position = navHit.position;
            ChangeState(EnemyState.Recovery);
            return;
        }

        Vector3 oldPosition = transform.position;

        agent.Move(dashDirection * step);

        Vector3 newPosition = transform.position;

        CheckDashHit(oldPosition, newPosition);

        if (Time.time >= stateEndTime)
            ChangeState(EnemyState.Recovery);
    }

    private void CheckDashHit(Vector3 oldPosition, Vector3 newPosition)
    {
        if (hasHitPlayer || player == null)
            return;

        Vector3 start = oldPosition + Vector3.up;
        Vector3 end = newPosition + Vector3.up;

        Vector3 movement = end - start;
        float distance = movement.magnitude;

        Vector3 targetPosition = player.position;

        CharacterController controller =
            player.GetComponent<CharacterController>();

        if (controller != null)
            targetPosition = player.TransformPoint(controller.center);

        // 檢查玩家是否位於衝刺路徑附近
        Vector3 closestPoint = start;

        if (distance > 0.001f)
        {
            float t = Mathf.Clamp01(
                Vector3.Dot(targetPosition - start, movement)
                / movement.sqrMagnitude
            );

            closestPoint = start + movement * t;
        }

        if (Vector3.Distance(closestPoint, targetPosition) <= hitRadius)
        {
            PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();

            if (playerHealth != null)
            {
                playerHealth.TakeDamage(dashDamage, gameObject);
                hasHitPlayer = true;

                Debug.Log($"{name}: Dash hit Player!");
            }
        }
    }

    private void UpdateRecovery()
    {
        enemyMovement.Stop();

        if (Time.time >= stateEndTime)
            ChangeState(EnemyState.Chase);
    }

    private bool HasLineOfSight()
    {
        Vector3 start = transform.position + Vector3.up;
        Vector3 end = player.position + Vector3.up;

        return !Physics.Linecast(
            start,
            end,
            obstacleMask,
            QueryTriggerInteraction.Ignore);
    }

    private void HandleDeath(GameObject attacker)
    {
        ChangeState(EnemyState.Dead);
    }

    private void ChangeState(EnemyState newState)
    {
        if (currentState == newState)
            return;

        currentState = newState;

        Debug.Log($"{name}: State -> {currentState}");

        switch (newState)
        {
            case EnemyState.Idle:
                enemyMovement.Stop();
                break;

            case EnemyState.Charge:
                enemyMovement.Stop();
                stateEndTime = Time.time + chargeDuration;
                break;

            case EnemyState.Dash:
                dashDirection =
                    (player.position - transform.position).normalized;

                dashDirection.y = 0f;
                dashDirection.Normalize();

                hasHitPlayer = false;
                stateEndTime = Time.time + dashDuration;

                agent.isStopped = false;
                break;

            case EnemyState.Recovery:
                enemyMovement.Stop();
                stateEndTime = Time.time + recoveryDuration;
                nextDashTime = Time.time + dashCooldown;
                break;

            case EnemyState.Dead:
                enemyMovement.Stop();
                break;
        }
    }
}
