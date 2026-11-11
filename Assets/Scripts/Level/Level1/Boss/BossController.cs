
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class BossController : MonoBehaviour
{
    public enum BossState
    {
        Idle,
        Chase,
        MeleeAttack,
        ChargeAttack,
        DaggerAttack,
        Dead
    }

    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private Animator animator;
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private BossChargeAttack chargeAttack;
    [SerializeField] private BossDaggerAttack daggerAttack;

    [Header("Detection")]
    [SerializeField] private float detectionRange = 20f;
    [SerializeField] private float meleeRange = 2.5f;
    [SerializeField] private float chargeMinRange = 5f;
    [SerializeField] private float chargeMaxRange = 15f;
    [SerializeField] private float daggerMinRange = 4f;
    [SerializeField] private float daggerMaxRange = 18f;

    [Header("Combat")]
    [SerializeField] private float meleeCooldown = 2.5f;
    [SerializeField] private float chargeCooldown = 7f;
    [SerializeField] private float daggerCooldown = 4f;

    [SerializeField] private float meleeDuration = 1.2f;
    [SerializeField] private float daggerDuration = 1.5f;

    [Header("Global Attack Settings")]
    [SerializeField] private float globalAttackInterval = 1.5f;

    [Header("Movement")]
    [SerializeField] private float rotationSpeed = 10f;

    public BossState CurrentState { get; private set; }

    private float nextMeleeTime;
    private float nextChargeTime;
    private float nextDaggerTime;
    private float nextAttackTime;

    private bool isAttacking;
    private bool isDead;

    private void Start()
    {
        ChangeState(BossState.Idle);
    }

    private void Update()
    {
        if (isDead || player == null || isAttacking)
            return;

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        // Player is outside detection range
        if (distance > detectionRange)
        {
            ChangeState(BossState.Idle);
            return;
        }

        // Check global attack interval
        if (Time.time >= nextAttackTime)
        {
            // 1. Melee Attack
            if (distance <= meleeRange &&
                Time.time >= nextMeleeTime)
            {
                StartCoroutine(MeleeRoutine());
                return;
            }

            // 2. Dagger Attack
            if (daggerAttack != null &&
                distance >= daggerMinRange &&
                distance <= daggerMaxRange &&
                Time.time >= nextDaggerTime)
            {
                StartCoroutine(DaggerRoutine());
                return;
            }

            // 3. Charge Attack
            if (chargeAttack != null &&
                distance >= chargeMinRange &&
                distance <= chargeMaxRange &&
                Time.time >= nextChargeTime)
            {
                StartCoroutine(ChargeRoutine());
                return;
            }
        }

        // Chase player when no attack is available
        ChangeState(BossState.Chase);

        if (agent != null && agent.isOnNavMesh)
        {
            agent.isStopped = false;
            agent.SetDestination(player.position);

            if (animator != null)
            {
                animator.SetFloat(
                    "Speed",
                    agent.velocity.magnitude > 3f ? 1f : 0.5f
                );
            }
        }
    }

    // =====================================
    // Melee Attack
    // =====================================

    private IEnumerator MeleeRoutine()
    {
        isAttacking = true;
        ChangeState(BossState.MeleeAttack);

        nextMeleeTime = Time.time + meleeCooldown;

        StopAgent();
        FacePlayer();

        animator.SetFloat("Speed", 0f);
        animator.SetTrigger("Attack");

        yield return new WaitForSeconds(meleeDuration);

        FinishAttack();
    }

    // =====================================
    // Dagger Attack
    // =====================================

    private IEnumerator DaggerRoutine()
    {
        isAttacking = true;
        ChangeState(BossState.DaggerAttack);

        nextDaggerTime = Time.time + daggerCooldown;

        StopAgent();
        FacePlayer();

        animator.SetFloat("Speed", 0f);
        daggerAttack.StartDaggerAttack();

        yield return new WaitForSeconds(daggerDuration);

        FinishAttack();
    }

    // =====================================
    // Charge Attack
    // =====================================

    private IEnumerator ChargeRoutine()
    {
        isAttacking = true;
        ChangeState(BossState.ChargeAttack);

        nextChargeTime = Time.time + chargeCooldown;

        StopAgent();
        animator.SetFloat("Speed", 0f);

        chargeAttack.StartCharge();

        // Wait until charge and sword slash finish
        yield return new WaitUntil(
            () => !chargeAttack.IsCharging
        );

        FinishAttack();
    }

    // =====================================
    // Global Attack Control
    // =====================================

    private void FinishAttack()
    {
        // Every attack must wait before the next one
        nextAttackTime =
            Time.time + globalAttackInterval;

        isAttacking = false;
    }

    // =====================================
    // FSM
    // =====================================

    private void ChangeState(BossState newState)
    {
        if (CurrentState == newState)
            return;

        CurrentState = newState;

        if (newState == BossState.Idle)
        {
            StopAgent();

            if (animator != null)
                animator.SetFloat("Speed", 0f);
        }
    }

    // =====================================
    // Movement
    // =====================================

    private void StopAgent()
    {
        if (agent != null && agent.isOnNavMesh)
        {
            agent.isStopped = true;
            agent.ResetPath();
        }
    }

    private void FacePlayer()
    {
        if (player == null)
            return;

        Vector3 direction =
            player.position - transform.position;

        direction.y = 0f;

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }
    }

    // =====================================
    // Death
    // =====================================

    public void Die()
    {
        if (isDead)
            return;

        isDead = true;
        isAttacking = false;

        if (chargeAttack != null)
            chargeAttack.CancelCharge();

        StopAllCoroutines();
        StopAgent();

        CurrentState = BossState.Dead;

        if (animator != null)
        {
            animator.SetBool("IsCharging", false);
            animator.SetFloat("Speed", 0f);
            animator.SetTrigger("Die");
        }
    }
}
