using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(EnemyHealth))]
[RequireComponent(typeof(EnemyAttack))]
[RequireComponent(typeof(EnemyMovement))]
[RequireComponent(typeof(NavMeshAgent))]
public class ThunderSentinelAI : MonoBehaviour
{
    public enum SentinelState
    {
        Idle,
        Chase,
        Charging,
        Firing,
        Recovery,
        Dead
    }

    [Header("Detection")]
    [SerializeField, Min(0.1f)] private float detectionRange = 22f;
    [SerializeField, Min(0.1f)] private float beamRange = 16f;

    [Header("Lightning Beam")]
    [SerializeField, Min(0.1f)] private float attackInterval = 5f;
    [SerializeField, Min(0f)] private float chargeDuration = 0.5f;
    [SerializeField, Min(0.1f)] private float beamDuration = 3f;
    [SerializeField, Min(0.1f)] private float damagePerSecond = 15f;
    [SerializeField, Min(0.05f)] private float damageTickInterval = 0.25f;
    [SerializeField, Min(0f)] private float aimTurnSpeed = 25f;
    [SerializeField, Min(0.01f)] private float beamWidth = 0.16f;
    [SerializeField] private Transform beamOrigin;
    [SerializeField] private Material beamMaterial;

    [Header("Beam Colors")]
    [SerializeField] private Color chargeColor = new Color(1f, 0.85f, 0.2f, 1f);
    [SerializeField] private Color beamColor = new Color(0.25f, 0.85f, 1f, 1f);

    [Header("Audio (Leave empty to use default procedural SFX)")]
    [SerializeField] private bool useDefaultSfxWhenEmpty = true;
    [SerializeField] private AudioClip chargeSfx;
    [SerializeField] private AudioClip beamLoopSfx;
    [SerializeField] private AudioClip deathSfx;
    [SerializeField, Range(0f, 1f)] private float sfxVolume = 0.8f;
    [SerializeField, Min(1f)] private float audioMaxDistance = 40f;

    [Header("Runtime")]
    [SerializeField] private SentinelState currentState = SentinelState.Idle;

    private EnemyHealth enemyHealth;
    private EnemyAttack enemyAttack;
    private EnemyMovement enemyMovement;
    private NavMeshAgent agent;
    private Transform player;
    private PlayerHealth playerHealth;
    private LineRenderer beamRenderer;
    private Material beamMaterialInstance;
    private AudioSource beamAudioSource;
    private Vector3 beamDirection;
    private float nextAttackTime;
    private float nextDamageTime;
    private bool isAttacking;

    public SentinelState CurrentState => currentState;

    private void Awake()
    {
        enemyHealth = GetComponent<EnemyHealth>();
        enemyAttack = GetComponent<EnemyAttack>();
        enemyMovement = GetComponent<EnemyMovement>();
        agent = GetComponent<NavMeshAgent>();
        CreateBeamRenderer();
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

        HideBeam();
    }

    private void OnDestroy()
    {
        if (beamMaterialInstance != null)
            Destroy(beamMaterialInstance);
    }

    private void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject == null)
            return;

        player = playerObject.transform;
        playerHealth = playerObject.GetComponentInParent<PlayerHealth>();
        nextAttackTime = Time.time + attackInterval;
    }

    private void Update()
    {
        if (enemyHealth == null || enemyHealth.IsDead)
        {
            ChangeState(SentinelState.Dead);
            return;
        }

        if (isAttacking)
            return;

        if (player == null)
        {
            enemyMovement.Stop();
            ChangeState(SentinelState.Idle);
            return;
        }

        float distance = Vector3.Distance(transform.position, player.position);
        if (distance > detectionRange)
        {
            enemyMovement.Stop();
            ChangeState(SentinelState.Idle);
            return;
        }

        if (distance <= beamRange && Time.time >= nextAttackTime)
        {
            StartCoroutine(BeamAttackRoutine());
            return;
        }

        if (distance > beamRange)
        {
            enemyMovement.MoveTo(player.position);
            ChangeState(SentinelState.Chase);
        }
        else
        {
            enemyMovement.Stop();
            FacePlayer();
            ChangeState(SentinelState.Recovery);
        }
    }

    private IEnumerator BeamAttackRoutine()
    {
        isAttacking = true;
        enemyMovement.Stop();
        nextAttackTime = Time.time + attackInterval;
        beamDirection = GetDirectionToPlayer();
        ChangeState(SentinelState.Charging);
        ShowBeam(chargeColor, beamWidth * 0.35f);

        if (chargeDuration > 0f)
            PlayBeamAudio(ResolveClip(chargeSfx, Level3ProceduralSfx.GetThunderChargeClip), false);

        float chargeEndTime = Time.time + chargeDuration;
        while (Time.time < chargeEndTime && player != null && !enemyHealth.IsDead)
        {
            if (Vector3.Distance(transform.position, player.position) > detectionRange)
            {
                HideBeam();
                isAttacking = false;
                ChangeState(SentinelState.Idle);
                yield break;
            }

            AimAtPlayer();
            UpdateBeam(false);
            yield return null;
        }

        if (player == null || enemyHealth.IsDead)
        {
            HideBeam();
            isAttacking = false;
            yield break;
        }

        ChangeState(SentinelState.Firing);
        SetBeamStyle(beamColor, beamWidth);
        PlayBeamAudio(ResolveClip(beamLoopSfx, Level3ProceduralSfx.GetThunderBeamLoopClip), true);
        float beamEndTime = Time.time + beamDuration;
        nextDamageTime = Time.time;

        while (Time.time < beamEndTime && player != null && !enemyHealth.IsDead)
        {
            AimAtPlayer();
            UpdateBeam(true);
            yield return null;
        }

        HideBeam();
        isAttacking = false;
        ChangeState(SentinelState.Recovery);
    }

    private void SetupAudio()
    {
        beamAudioSource = gameObject.AddComponent<AudioSource>();
        beamAudioSource.playOnAwake = false;
        beamAudioSource.spatialBlend = 1f;
        beamAudioSource.rolloffMode = AudioRolloffMode.Logarithmic;
        beamAudioSource.minDistance = 4f;
        beamAudioSource.maxDistance = audioMaxDistance;
    }

    private AudioClip ResolveClip(AudioClip customClip, Func<AudioClip> defaultFactory)
    {
        if (customClip != null)
            return customClip;

        return useDefaultSfxWhenEmpty ? defaultFactory() : null;
    }

    private void PlayBeamAudio(AudioClip clip, bool loop)
    {
        if (beamAudioSource == null)
            return;

        beamAudioSource.Stop();
        if (clip == null || sfxVolume <= 0f)
            return;

        beamAudioSource.clip = clip;
        beamAudioSource.loop = loop;
        beamAudioSource.volume = sfxVolume;
        beamAudioSource.pitch = 1f;
        beamAudioSource.Play();
    }

    private void StopBeamAudio()
    {
        if (beamAudioSource != null && beamAudioSource.isPlaying)
            beamAudioSource.Stop();
    }

    private void CreateBeamRenderer()
    {
        GameObject beamObject = new GameObject("LightningBeam");
        beamObject.transform.SetParent(transform, false);

        beamRenderer = beamObject.AddComponent<LineRenderer>();
        beamRenderer.useWorldSpace = true;
        beamRenderer.positionCount = 2;
        beamRenderer.textureMode = LineTextureMode.Stretch;
        beamRenderer.alignment = LineAlignment.View;
        beamRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        beamRenderer.receiveShadows = false;

        if (beamMaterial != null)
        {
            beamMaterialInstance = new Material(beamMaterial);
            beamMaterialInstance.EnableKeyword("_EMISSION");
            beamRenderer.sharedMaterial = beamMaterialInstance;
        }

        beamRenderer.enabled = false;
    }

    private void ShowBeam(Color color, float width)
    {
        if (beamRenderer == null)
            return;

        beamRenderer.enabled = true;
        SetBeamStyle(color, width);
    }

    private void SetBeamStyle(Color color, float width)
    {
        if (beamRenderer == null)
            return;

        beamRenderer.startColor = Color.white;
        beamRenderer.endColor = Color.white;
        if (beamMaterialInstance != null)
        {
            beamMaterialInstance.SetColor("_BaseColor", color);
            beamMaterialInstance.SetColor("_Color", color);
            beamMaterialInstance.SetColor("_EmissionColor", color * 2f);
        }
        beamRenderer.startWidth = width;
        beamRenderer.endWidth = width * 0.65f;
    }

    private void UpdateBeam(bool dealDamage)
    {
        Vector3 origin = GetBeamOrigin();
        Vector3 end = origin + beamDirection * beamRange;
        bool hitTarget = TryGetFirstBeamHit(origin, out RaycastHit hit);

        if (hitTarget)
        {
            end = hit.point;

            if (dealDamage &&
                playerHealth != null &&
                hit.collider.GetComponentInParent<PlayerHealth>() == playerHealth &&
                Time.time >= nextDamageTime)
            {
                enemyAttack.DealDamage(
                    player.gameObject,
                    damagePerSecond * damageTickInterval);
                nextDamageTime = Time.time + damageTickInterval;
            }
        }

        if (beamRenderer != null)
        {
            beamRenderer.SetPosition(0, origin);
            beamRenderer.SetPosition(1, end);
        }
    }

    private bool TryGetFirstBeamHit(Vector3 origin, out RaycastHit firstHit)
    {
        firstHit = default;
        RaycastHit[] hits = Physics.RaycastAll(
            origin,
            beamDirection,
            beamRange,
            ~0,
            QueryTriggerInteraction.Ignore);

        Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        foreach (RaycastHit candidate in hits)
        {
            if (candidate.transform == transform || candidate.transform.IsChildOf(transform))
                continue;

            firstHit = candidate;
            return true;
        }

        return false;
    }

    private void AimAtPlayer()
    {
        if (player == null)
            return;

        Vector3 targetDirection = GetDirectionToPlayer();
        if (targetDirection.sqrMagnitude < 0.001f)
            return;

        if (beamDirection.sqrMagnitude < 0.001f)
            beamDirection = targetDirection;

        Quaternion currentBeamRotation = Quaternion.LookRotation(beamDirection);
        Quaternion targetBeamRotation = Quaternion.LookRotation(targetDirection);
        Quaternion nextBeamRotation = Quaternion.RotateTowards(
            currentBeamRotation,
            targetBeamRotation,
            aimTurnSpeed * Time.deltaTime);
        beamDirection = nextBeamRotation * Vector3.forward;

        Vector3 horizontalDirection = beamDirection;
        horizontalDirection.y = 0f;
        if (horizontalDirection.sqrMagnitude > 0.001f)
        {
            Quaternion targetBodyRotation = Quaternion.LookRotation(horizontalDirection);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetBodyRotation,
                aimTurnSpeed * Time.deltaTime);
        }
    }

    private Vector3 GetDirectionToPlayer()
    {
        if (player == null)
            return transform.forward;

        Vector3 target = player.position + Vector3.up * 0.8f;
        return (target - GetBeamOrigin()).normalized;
    }

    private Vector3 GetBeamOrigin()
    {
        return beamOrigin != null
            ? beamOrigin.position
            : transform.position + Vector3.up * 0.8f;
    }

    private void FacePlayer()
    {
        if (player == null)
            return;

        Vector3 direction = player.position - transform.position;
        direction.y = 0f;
        FaceDirection(direction);
    }

    private void FaceDirection(Vector3 direction)
    {
        direction.y = 0f;
        if (direction.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.LookRotation(direction);
    }

    private void HideBeam()
    {
        if (beamRenderer != null)
            beamRenderer.enabled = false;

        StopBeamAudio();
    }

    private void HandleDeath(GameObject attacker)
    {
        StopAllCoroutines();
        HideBeam();
        isAttacking = false;
        enemyMovement.Stop();
        ChangeState(SentinelState.Dead);

        AudioClip clip = ResolveClip(deathSfx, Level3ProceduralSfx.GetThunderDeathClip);
        Level3ProceduralSfx.PlayOneShot3D(clip, transform.position, sfxVolume, 1f, 4f, audioMaxDistance);
    }

    private void ChangeState(SentinelState newState)
    {
        if (currentState == newState)
            return;

        currentState = newState;
    }
}