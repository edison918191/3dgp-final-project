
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
        SwordWaveAttack,
        PhaseTransition,
        Dead
    }

    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private Animator animator;
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private BossChargeAttack chargeAttack;
    [SerializeField] private BossDaggerAttack daggerAttack;
    [SerializeField] private BossSwordWaveAttack swordWaveAttack;

    [Header("Detection")]
    [SerializeField] private float detectionRange = 20f;
    [SerializeField] private float meleeRange = 2.5f;
    [SerializeField] private float chargeMinRange = 5f;
    [SerializeField] private float chargeMaxRange = 15f;
    [SerializeField] private float daggerMinRange = 4f;
    [SerializeField] private float daggerMaxRange = 18f;
    [SerializeField] private float swordWaveMinRange = 6f;
    [SerializeField] private float swordWaveMaxRange = 20f;

    [Header("Combat")]
    [SerializeField] private float meleeCooldown = 2.5f;
    [SerializeField] private float chargeCooldown = 7f;
    [SerializeField] private float daggerCooldown = 4f;
    [SerializeField] private float swordWaveCooldown = 8f;
    [SerializeField] private float meleeDuration = 1.2f;
    [SerializeField] private float daggerDuration = 1.5f;
    [SerializeField] private float swordWaveDuration = 1.5f;

    [Header("Phase 2")]
    [SerializeField] private float phase2Threshold = 0.5f;
    [SerializeField] private float transitionDuration = 3f;
    [SerializeField] private float phase2MoveMultiplier = 1.3f;
    [SerializeField] private ParticleSystem phase2Aura;

    [Header("Dark Aura Effects")]
    [SerializeField] private ParticleSystem darkSmoke;
    [SerializeField] private ParticleSystem redEnergy;
    [SerializeField] private ParticleSystem energyBurst;

    public bool IsInvincible { get; private set; }
    public bool IsPhase2 { get; private set; }

    private bool isTransitioning;
    private float originalMoveSpeed;

    [Header("Global Attack Settings")]
    [SerializeField] private float globalAttackInterval = 1.5f;

    [Header("Movement")]
    [SerializeField] private float rotationSpeed = 10f;

    public BossState CurrentState { get; private set; }

    private float nextMeleeTime;
    private float nextChargeTime;
    private float nextDaggerTime;
    private float nextSwordWaveTime;
    private float nextAttackTime;

    private bool isAttacking;
    private bool isDead;

    private void Start()
    {
        if (agent != null)
            originalMoveSpeed = agent.speed;

        // Stop original Phase 2 transition aura
        if (phase2Aura != null)
        {
            phase2Aura.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );
        }

        // Stop Dark Aura effects at the beginning
        if (darkSmoke != null)
        {
            darkSmoke.Stop(
                false,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );
        }

        if (redEnergy != null)
        {
            redEnergy.Stop(
                false,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );
        }

        if (energyBurst != null)
        {
            energyBurst.Stop(
                false,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );
        }

        ChangeState(BossState.Idle);
    }

    private void Update()
    {
        if (isDead || player == null ||
            isAttacking || isTransitioning)
            return;

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        if (distance > detectionRange)
        {
            ChangeState(BossState.Idle);
            return;
        }

        if (Time.time >= nextAttackTime)
        {
            // Normal melee attack
            if (distance <= meleeRange &&
                Time.time >= nextMeleeTime)
            {
                StartCoroutine(MeleeRoutine());
                return;
            }

            // Phase 2 exclusive sword wave
            if (IsPhase2 &&
                swordWaveAttack != null &&
                distance >= swordWaveMinRange &&
                distance <= swordWaveMaxRange &&
                Time.time >= nextSwordWaveTime)
            {
                StartCoroutine(SwordWaveRoutine());
                return;
            }

            // Dagger attack
            if (daggerAttack != null &&
                distance >= daggerMinRange &&
                distance <= daggerMaxRange &&
                Time.time >= nextDaggerTime)
            {
                StartCoroutine(DaggerRoutine());
                return;
            }

            // Charge attack
            if (chargeAttack != null &&
                distance >= chargeMinRange &&
                distance <= chargeMaxRange &&
                Time.time >= nextChargeTime)
            {
                StartCoroutine(ChargeRoutine());
                return;
            }
        }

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

    private IEnumerator ChargeRoutine()
    {
        isAttacking = true;
        ChangeState(BossState.ChargeAttack);

        nextChargeTime = Time.time + chargeCooldown;

        StopAgent();
        animator.SetFloat("Speed", 0f);

        chargeAttack.StartCharge();

        yield return new WaitUntil(
            () => !chargeAttack.IsCharging
        );

        FinishAttack();
    }

    private IEnumerator SwordWaveRoutine()
    {
        isAttacking = true;
        ChangeState(BossState.SwordWaveAttack);

        nextSwordWaveTime = Time.time + swordWaveCooldown;

        StopAgent();
        FacePlayer();

        if (animator != null)
            animator.SetFloat("Speed", 0f);

        swordWaveAttack.StartSwordWave();

        yield return new WaitForSeconds(swordWaveDuration);

        FinishAttack();
    }

    private void FinishAttack()
    {
        nextAttackTime =
            Time.time + globalAttackInterval;

        isAttacking = false;
    }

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

    public void CheckPhaseTransition(
        float currentHP,
        float maxHP)
    {
        if (isDead || isTransitioning ||
            IsPhase2 || maxHP <= 0f)
            return;

        if (currentHP / maxHP <= phase2Threshold)
        {
            StopAllCoroutines();
            StartCoroutine(PhaseTransitionRoutine());
        }
    }

    private IEnumerator PhaseTransitionRoutine()
    {
        isTransitioning = true;
        IsInvincible = true;

        if (chargeAttack != null)
            chargeAttack.CancelCharge();

        if (swordWaveAttack != null)
            swordWaveAttack.CancelSwordWave();

        isAttacking = false;

        ChangeState(BossState.PhaseTransition);
        StopAgent();

        if (animator != null)
        {
            animator.SetBool("IsCharging", false);
            animator.SetFloat("Speed", 0f);
        }

        // Original Phase 2 transition aura
        if (phase2Aura != null)
            phase2Aura.Play();

        // Start continuous Dark Aura
        if (darkSmoke != null)
            darkSmoke.Play(false);

        if (redEnergy != null)
            redEnergy.Play(false);

        // Play one-time Energy Burst
        if (energyBurst != null)
            energyBurst.Play(false);

        Debug.Log("Boss Phase Transition Started!");

        yield return new WaitForSeconds(transitionDuration);

        // Stop original transition aura
        if (phase2Aura != null)
        {
            phase2Aura.Stop(
                true,
                ParticleSystemStopBehavior.StopEmitting
            );
        }

        // Dark Smoke and Red Energy continue playing
        IsPhase2 = true;
        IsInvincible = false;
        isTransitioning = false;

        if (agent != null)
        {
            agent.speed =
                originalMoveSpeed * phase2MoveMultiplier;
        }

        nextAttackTime =
            Time.time + globalAttackInterval;

        ChangeState(BossState.Idle);

        Debug.Log("Boss Entered Phase 2!");
    }

    public void Die()
    {
        if (isDead)
            return;

        isDead = true;
        isAttacking = false;

        if (chargeAttack != null)
            chargeAttack.CancelCharge();

        if (swordWaveAttack != null)
            swordWaveAttack.CancelSwordWave();

        StopAllCoroutines();
        StopAgent();

        // Stop Dark Aura effects when Boss dies
        if (darkSmoke != null)
        {
            darkSmoke.Stop(
                false,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );
        }

        if (redEnergy != null)
        {
            redEnergy.Stop(
                false,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );
        }

        if (energyBurst != null)
        {
            energyBurst.Stop(
                false,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );
        }

        CurrentState = BossState.Dead;

        if (animator != null)
        {
            animator.SetBool("IsCharging", false);
            animator.SetFloat("Speed", 0f);
            animator.SetTrigger("Die");
        }

        BossVictoryTrigger victoryTrigger =
            GetComponent<BossVictoryTrigger>();

        if (victoryTrigger != null)
        {
            victoryTrigger.NotifyBossDefeated();
        }
    }
}
