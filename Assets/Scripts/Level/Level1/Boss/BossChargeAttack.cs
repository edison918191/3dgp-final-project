
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class BossChargeAttack : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private Animator animator;
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private BossMeleeAttack meleeAttack;

    [Header("Charge Settings")]
    [SerializeField] private float windupTime = 0.8f;
    [SerializeField] private float chargeSpeed = 12f;
    [SerializeField] private float chargeDuration = 0.5f;
    [SerializeField] private float stopDistance = 2f;

    [Header("Attack Settings")]
    [SerializeField] private float attackDuration = 1.2f;

    public bool IsCharging { get; private set; }

    private Coroutine chargeCoroutine;

    public void StartCharge()
    {
        if (IsCharging || player == null || animator == null)
            return;

        IsCharging = true;
        chargeCoroutine = StartCoroutine(ChargeRoutine());
    }

    private IEnumerator ChargeRoutine()
    {
        // Stop normal NavMesh movement
        if (agent != null && agent.isOnNavMesh)
        {
            agent.isStopped = true;
            agent.ResetPath();
        }

        // Phase 1: Windup
        animator.SetFloat("Speed", 0f);
        FacePlayer();

        yield return new WaitForSeconds(windupTime);

        // Lock the player's position
        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.001f)
        {
            direction.Normalize();
            transform.rotation = Quaternion.LookRotation(direction);
        }
        else
        {
            direction = transform.forward;
        }

        // Phase 2: Charge
        animator.SetBool("IsCharging", true);

        float elapsed = 0f;

        while (elapsed < chargeDuration)
        {
            Vector3 toPlayer = player.position - transform.position;
            toPlayer.y = 0f;

            if (toPlayer.magnitude <= stopDistance)
                break;

            float step = chargeSpeed * Time.deltaTime;
            Vector3 movement = direction * step;

            if (agent != null && agent.isOnNavMesh)
            {
                agent.Move(movement);
            }
            else
            {
                transform.position += movement;
            }

            elapsed += Time.deltaTime;
            yield return null;
        }

        animator.SetBool("IsCharging", false);

        // Phase 3: Sword Slash
        animator.SetFloat("Speed", 0f);

        if (meleeAttack != null)
        {
            meleeAttack.PrepareChargeSlash();
        }
        else
        {
            Debug.LogError(
                "Charge Attack: meleeAttack is NULL!"
            );
        }

        animator.SetTrigger("Attack");

        // Animation Event calls DealDamage()
        yield return new WaitForSeconds(attackDuration);

        // Resume normal movement
        if (agent != null && agent.isOnNavMesh)
        {
            agent.isStopped = false;
        }

        chargeCoroutine = null;
        IsCharging = false;
    }

    private void FacePlayer()
    {
        if (player == null)
            return;

        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.001f)
        {
            transform.rotation =
                Quaternion.LookRotation(direction);
        }
    }

    public void CancelCharge()
    {
        if (meleeAttack != null)
            meleeAttack.CancelChargeSlash();

        if (chargeCoroutine != null)
        {
            StopCoroutine(chargeCoroutine);
            chargeCoroutine = null;
        }

        IsCharging = false;

        if (agent != null && agent.isOnNavMesh)
        {
            agent.isStopped = true;
            agent.ResetPath();
        }

        if (animator != null)
            animator.SetBool("IsCharging", false);
    }
}
