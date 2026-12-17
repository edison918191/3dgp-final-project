using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(EnemyHealth))]
[RequireComponent(typeof(EnemyAttack))]
[RequireComponent(typeof(EnemyMovement))]
[RequireComponent(typeof(NavMeshAgent))]
public class TeleportRobotAI : MonoBehaviour
{
    public enum RobotState
    {
        Idle,
        Chase,
        Teleporting,
        Attack,
        Recovery,
        Dead
    }

    [Header("Detection and Attack")]
    [SerializeField, Min(0.1f)] private float detectionRange = 18f;
    [SerializeField, Min(0.1f)] private float teleportTriggerRange = 9f;
    [SerializeField, Min(0.1f)] private float attackRange = 2f;
    [SerializeField, Min(0f)] private float attackDamage = 15f;
    [SerializeField, Min(0f)] private float attackCooldown = 1f;

    [Header("Teleport")]
    [SerializeField, Min(0f)] private float teleportCooldown = 5f;
    [SerializeField, Min(0.1f)] private float landingDistance = 4.2f;
    [SerializeField, Min(0.1f)] private float navMeshSampleRadius = 2f;
    [SerializeField, Min(0f)] private float teleportFadeDuration = 0.12f;
    [SerializeField, Min(0f)] private float teleportTelegraphDuration = 0.5f;
    [SerializeField, Min(0.1f)] private float dashDistance = 3.7f;
    [SerializeField, Min(0.1f)] private float dashSpeed = 14f;
    [SerializeField, Min(0.1f)] private float dashHitRadius = 0.65f;
    [SerializeField, Min(0f)] private float stationaryAfterDash = 1.2f;
    [SerializeField] private LayerMask obstacleMask = 1;

    [Header("Audio (Leave empty to use default procedural SFX)")]
    [SerializeField] private bool useDefaultSfxWhenEmpty = true;
    [SerializeField] private AudioClip teleportSfx;
    [SerializeField] private AudioClip attackSfx;
    [SerializeField] private AudioClip recoverySfx;
    [SerializeField] private AudioClip deathSfx;
    [SerializeField, Range(0f, 1f)] private float sfxVolume = 0.8f;
    [SerializeField, Min(1f)] private float audioMaxDistance = 35f;

    [Header("Runtime")]
    [SerializeField] private RobotState currentState = RobotState.Idle;

    private EnemyHealth enemyHealth;
    private EnemyAttack enemyAttack;
    private EnemyMovement enemyMovement;
    private NavMeshAgent agent;
    private Transform player;
    private Renderer[] bodyRenderers;
    private AudioSource sfxSource;
    private bool isActing;
    private float nextAttackTime;
    private float nextTeleportTime;
    private float stationaryUntil;

    public RobotState CurrentState => currentState;

    private void Awake()
    {
        enemyHealth = GetComponent<EnemyHealth>();
        enemyAttack = GetComponent<EnemyAttack>();
        enemyMovement = GetComponent<EnemyMovement>();
        agent = GetComponent<NavMeshAgent>();
        bodyRenderers = GetComponentsInChildren<Renderer>(true);

        landingDistance = Mathf.Max(0.1f, landingDistance);
        SetupAudio();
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
    }

    private void Update()
    {
        if (enemyHealth == null || enemyHealth.IsDead)
        {
            ChangeState(RobotState.Dead);
            return;
        }

        if (isActing)
            return;

        if (player == null)
        {
            ChangeState(RobotState.Idle);
            enemyMovement.Stop();
            return;
        }

        if (Time.time < stationaryUntil)
        {
            enemyMovement.Stop();
            FacePlayer();
            ChangeState(RobotState.Recovery);
            return;
        }

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance > detectionRange)
        {
            enemyMovement.Stop();
            ChangeState(RobotState.Idle);
            return;
        }

        if (distance <= attackRange && Time.time >= nextAttackTime)
        {
            StartCoroutine(AttackThenRecover(false));
            return;
        }

        if (distance > attackRange &&
            distance <= teleportTriggerRange &&
            Time.time >= nextTeleportTime)
        {
            StartCoroutine(AttackThenRecover(true));
            return;
        }

        if (distance > attackRange)
        {
            enemyMovement.MoveTo(player.position);
            ChangeState(RobotState.Chase);
        }
        else
        {
            enemyMovement.Stop();
            FacePlayer();
            ChangeState(RobotState.Recovery);
        }
    }

    private IEnumerator AttackThenRecover(bool teleportFirst)
    {
        isActing = true;
        enemyMovement.Stop();

        if (teleportFirst)
        {
            if (!TryFindTeleportPosition(out Vector3 destination))
            {
                isActing = false;
                enemyMovement.MoveTo(player.position);
                ChangeState(RobotState.Chase);
                yield break;
            }

            ChangeState(RobotState.Teleporting);
            SetBodyVisible(false);
            yield return new WaitForSeconds(teleportFadeDuration);

            bool warped = agent != null && agent.enabled && agent.isOnNavMesh &&
                          agent.Warp(destination);
            SetBodyVisible(true);

            if (!warped)
            {
                isActing = false;
                ChangeState(RobotState.Chase);
                yield break;
            }

            // 在瞬移落點播放，讓玩家在 0.5 秒預警期透過 3D 音效分辨敵人方位
            PlaySfx(ResolveClip(teleportSfx, Level3ProceduralSfx.GetTeleportWarpClip), 1f, 0.95f, 1.05f);

            nextTeleportTime = Time.time + teleportCooldown;
            FacePlayer();
            ChangeState(RobotState.Recovery);
            yield return new WaitForSeconds(teleportTelegraphDuration);

            if (player == null || enemyHealth.IsDead)
            {
                isActing = false;
                yield break;
            }

            yield return DashAttack();

            if (!enemyHealth.IsDead)
                PlaySfx(ResolveClip(recoverySfx, Level3ProceduralSfx.GetTeleportRecoveryClip), 0.7f, 0.95f, 1.05f);
        }
        else
        {
            FacePlayer();
            ChangeState(RobotState.Attack);
            PlaySfx(ResolveClip(attackSfx, Level3ProceduralSfx.GetTeleportAttackClip), 0.9f, 0.92f, 1.08f);

            if (player != null &&
                Vector3.Distance(transform.position, player.position) <= attackRange &&
                HasLineOfSight(transform.position))
            {
                enemyAttack.DealDamage(player.gameObject, attackDamage);
            }

            nextAttackTime = Time.time + attackCooldown;
            ChangeState(RobotState.Recovery);
            isActing = false;
            yield break;
        }

        nextAttackTime = Time.time + attackCooldown;
        stationaryUntil = Time.time + stationaryAfterDash;
        ChangeState(RobotState.Recovery);
        isActing = false;
    }

    private IEnumerator DashAttack()
    {
        if (player == null || agent == null || !agent.enabled || !agent.isOnNavMesh)
            yield break;

        Vector3 direction = player.position - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.001f)
            yield break;

        direction.Normalize();
        transform.rotation = Quaternion.LookRotation(direction);
        enemyMovement.Stop();
        agent.isStopped = false;
        ChangeState(RobotState.Attack);
        PlaySfx(ResolveClip(attackSfx, Level3ProceduralSfx.GetTeleportAttackClip), 1f, 0.92f, 1.08f);

        float remainingDistance = dashDistance;
        while (remainingDistance > 0f && player != null && !enemyHealth.IsDead)
        {
            Vector3 start = transform.position;
            float stepDistance = Mathf.Min(
                remainingDistance,
                dashSpeed * Time.deltaTime);
            Vector3 proposed = start + direction * stepDistance;

            float collisionRadius = Mathf.Max(0.1f, agent.radius * 0.8f);
            Vector3 castOrigin = start + Vector3.up * 0.5f;
            if (Physics.SphereCast(
                    castOrigin,
                    collisionRadius,
                    direction,
                    out RaycastHit obstacleHit,
                    stepDistance,
                    ~0,
                    QueryTriggerInteraction.Ignore))
            {
                PlayerHealth hitPlayer =
                    obstacleHit.collider.GetComponentInParent<PlayerHealth>();

                if (hitPlayer != null && !hitPlayer.IsDead)
                {
                    enemyAttack.DealDamage(player.gameObject, attackDamage);
                    break;
                }

                stepDistance = Mathf.Max(0f, obstacleHit.distance - 0.05f);
                proposed = start + direction * stepDistance;
            }

            if (NavMesh.Raycast(start, proposed, out NavMeshHit navHit, agent.areaMask))
            {
                proposed = navHit.position;
                stepDistance = Vector3.Distance(start, proposed);
            }

            if (stepDistance <= 0.01f)
                break;

            agent.Move(proposed - start);
            Vector3 end = transform.position;
            float movedDistance = Vector3.Distance(start, end);

            if (TryHitPlayerAlongDash(start, end))
                break;

            if (movedDistance <= 0.01f)
                break;

            remainingDistance -= movedDistance;

            yield return null;
        }

        agent.isStopped = true;
        agent.ResetPath();
    }

    private void SetupAudio()
    {
        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.spatialBlend = 1f;
        sfxSource.rolloffMode = AudioRolloffMode.Logarithmic;
        sfxSource.minDistance = 4f;
        sfxSource.maxDistance = audioMaxDistance;
    }

    private AudioClip ResolveClip(AudioClip customClip, System.Func<AudioClip> defaultFactory)
    {
        if (customClip != null)
            return customClip;

        return useDefaultSfxWhenEmpty ? defaultFactory() : null;
    }

    private void PlaySfx(AudioClip clip, float volumeScale = 1f, float minPitch = 1f, float maxPitch = 1f)
    {
        if (sfxSource == null || clip == null || sfxVolume <= 0f)
            return;

        sfxSource.pitch = Random.Range(minPitch, maxPitch);
        sfxSource.PlayOneShot(clip, sfxVolume * volumeScale);
    }

    private bool TryHitPlayerAlongDash(Vector3 start, Vector3 end)
    {
        if (player == null)
            return false;

        Vector3 startCenter = start + Vector3.up * 0.5f;
        Vector3 endCenter = end + Vector3.up * 0.5f;
        Collider[] hits = Physics.OverlapCapsule(
            startCenter,
            endCenter,
            dashHitRadius,
            ~0,
            QueryTriggerInteraction.Ignore);

        foreach (Collider hit in hits)
        {
            PlayerHealth targetHealth = hit.GetComponentInParent<PlayerHealth>();
            if (targetHealth == null || targetHealth.IsDead)
                continue;

            enemyAttack.DealDamage(player.gameObject, attackDamage);
            return true;
        }

        return false;
    }

    private bool TryFindTeleportPosition(out Vector3 destination)
    {
        destination = transform.position;
        if (player == null || agent == null || !agent.enabled || !agent.isOnNavMesh)
            return false;

        float minDistance = Mathf.Max(agent.radius + 0.65f, landingDistance - 0.5f);
        float maxDistance = landingDistance + 0.5f;
        if (maxDistance < minDistance)
            return false;

        float baseAngle = Random.Range(-35f, 35f);
        for (int i = 0; i < 12; i++)
        {
            float angle = baseAngle + i * 30f;
            Vector3 direction = Quaternion.Euler(0f, angle, 0f) * -player.forward;
            float radius = Random.Range(minDistance, maxDistance);
            Vector3 candidate = player.position + direction * radius;

            if (!NavMesh.SamplePosition(
                    candidate,
                    out NavMeshHit hit,
                    navMeshSampleRadius,
                    agent.areaMask))
                continue;

            float playerDistance = Vector3.Distance(hit.position, player.position);
            if (playerDistance < minDistance || playerDistance > maxDistance)
                continue;

            if (!HasLineOfSight(hit.position))
                continue;

            destination = hit.position;
            return true;
        }

        return false;
    }

    private bool HasLineOfSight(Vector3 origin)
    {
        if (player == null)
            return false;

        Vector3 start = origin + Vector3.up;
        Vector3 end = player.position + Vector3.up;
        return !Physics.Linecast(
            start,
            end,
            obstacleMask,
            QueryTriggerInteraction.Ignore);
    }

    private void FacePlayer()
    {
        if (player == null)
            return;

        Vector3 direction = player.position - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.LookRotation(direction);
    }

    private void SetBodyVisible(bool visible)
    {
        if (bodyRenderers == null)
            return;

        foreach (Renderer bodyRenderer in bodyRenderers)
        {
            if (bodyRenderer != null)
                bodyRenderer.enabled = visible;
        }
    }

    private void HandleDeath(GameObject attacker)
    {
        StopAllCoroutines();
        SetBodyVisible(true);
        isActing = false;
        ChangeState(RobotState.Dead);

        AudioClip clip = ResolveClip(deathSfx, Level3ProceduralSfx.GetRobotDeathClip);
        Level3ProceduralSfx.PlayOneShot3D(clip, transform.position, sfxVolume, 1f, 4f, audioMaxDistance);
    }

    private void ChangeState(RobotState newState)
    {
        if (currentState == newState)
            return;

        currentState = newState;
    }
}