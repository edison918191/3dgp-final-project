using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Stationary final boss. The core stays in place while its energy nodes orbit
/// it and it cycles through projectile, beam, and minion-summon attacks.
/// </summary>
[RequireComponent(typeof(SphereCollider))]
public class OmegaCoreAI : MonoBehaviour, IDamageable
{
    public enum CoreState
    {
        Dormant,
        ProjectileVolley,
        ChargingBeam,
        FiringBeam,
        Summoning,
        Dead
    }

    [Header("Health")]
    [SerializeField, Min(1f)] private float maxHealth = 1200f;
    [SerializeField] private GameObject bossHealthCanvasPrefab;
    [SerializeField] private string bossName = "OMEGA Core";

    [Header("Activation")]
    [SerializeField, Min(1f)] private float detectionRange = 35f;
    [SerializeField, Min(0f)] private float attackSpacing = 2.5f;

    [Header("Energy Projectiles")]
    [SerializeField, Min(0f)] private float initialProjectileDelay = 2f;
    [SerializeField, Min(0.1f)] private float projectileCooldown = 5f;
    [SerializeField, Min(1)] private int projectileVolleyCount = 3;
    [SerializeField, Min(0f)] private float projectileDamage = 20f;
    [SerializeField, Min(0.1f)] private float projectileSpeed = 12f;
    [SerializeField, Min(0.1f)] private float projectileRange = 30f;
    [SerializeField, Range(0f, 45f)] private float projectileSpread = 12f;

    [Header("Energy Beam")]
    [SerializeField, Min(0f)] private float initialBeamDelay = 6f;
    [SerializeField, Min(0.1f)] private float beamCooldown = 12f;
    [SerializeField, Min(0f)] private float beamChargeDuration = 0.8f;
    [SerializeField, Min(0.1f)] private float beamDuration = 2.5f;
    [SerializeField, Min(0f)] private float beamDamagePerSecond = 20f;
    [SerializeField, Min(0.05f)] private float beamDamageTick = 0.25f;
    [SerializeField, Min(1f)] private float beamRange = 32f;
    [SerializeField, Min(0f)] private float beamTurnSpeed = 25f;
    [SerializeField, Min(0.01f)] private float beamWidth = 0.24f;

    [Header("Summon")]
    [SerializeField, Min(0f)] private float initialSummonDelay = 11f;
    [SerializeField, Min(0.1f)] private float summonCooldown = 18f;
    [SerializeField, Min(1)] private int summonCount = 2;
    [SerializeField, Min(1)] private int maxSummonedAtOnce = 4;
    [SerializeField, Min(1f)] private float summonRadius = 4f;
    [SerializeField] private GameObject[] summonPrefabs;

    [Header("Visuals")]
    [SerializeField] private Material coreMaterial;
    [SerializeField] private Material energyMaterial;
    [SerializeField] private Material beamMaterial;
    [SerializeField] private Color chargeColor = new Color(1f, 0.75f, 0.12f, 1f);
    [SerializeField] private Color beamColor = new Color(0.2f, 0.8f, 1f, 1f);

    [Header("Audio (Leave empty to use default procedural SFX)")]
    [SerializeField] private bool useDefaultSfxWhenEmpty = true;
    [SerializeField] private AudioClip projectileSfx;
    [SerializeField] private AudioClip beamChargeSfx;
    [SerializeField] private AudioClip beamLoopSfx;
    [SerializeField] private AudioClip summonSfx;
    [SerializeField] private AudioClip deathSfx;
    [SerializeField, Range(0f, 1f)] private float sfxVolume = 0.9f;
    [SerializeField, Min(1f)] private float audioMaxDistance = 60f;

    private AudioSource oneShotAudioSource;
    private AudioSource beamAudioSource;

    [Header("Runtime")]
    [SerializeField] private CoreState currentState = CoreState.Dormant;

    private SphereCollider coreCollider;
    private Transform player;
    private PlayerHealth playerHealth;
    private BossHealthUI bossHealthUI;
    private LineRenderer beamRenderer;
    private Material beamMaterialInstance;
    private Vector3 beamDirection;
    private float currentHealth;
    private float nextProjectileTime;
    private float nextBeamTime;
    private float nextSummonTime;
    private float nextActionTime;
    private float nextBeamDamageTime;
    private float orbitAngle;
    private bool isAttacking;
    private bool isDead;
    private int summonPrefabIndex;

    private readonly List<GameObject> summonedEnemies = new List<GameObject>();
    private readonly List<OrbitNode> orbitNodes = new List<OrbitNode>();

    public CoreState CurrentState => currentState;
    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;

    private struct OrbitNode
    {
        public Transform transform;
        public float radius;
        public float height;
        public float phase;
        public float speed;
    }

    private void Awake()
    {
        coreCollider = GetComponent<SphereCollider>();
        currentHealth = maxHealth;
        CreateEnergyNodes();
        CreateBeamRenderer();
        SetupAudio();
    }

    private void Start()
    {
        FindPlayer();
        CreateBossHealthUI();

        nextProjectileTime = Time.time + initialProjectileDelay;
        nextBeamTime = Time.time + initialBeamDelay;
        nextSummonTime = Time.time + initialSummonDelay;

        StartCoroutine(CombatRoutine());
    }

    private void Update()
    {
        orbitAngle += 45f * Time.deltaTime;
        UpdateEnergyNodes();

        if (player == null && !isDead)
            FindPlayer();
    }

    public void TakeDamage(float damage, GameObject attacker)
    {
        if (isDead || damage <= 0f)
            return;

        currentHealth = Mathf.Max(0f, currentHealth - damage);
        if (bossHealthUI != null)
            bossHealthUI.UpdateHealth(currentHealth, maxHealth);

        if (currentHealth <= 0f)
            Die();
    }

    private bool CanSummonNow()
    {
        CleanupSummonedEnemies();
        return Time.time >= nextSummonTime && summonedEnemies.Count < maxSummonedAtOnce;
    }

    private IEnumerator CombatRoutine()
    {
        while (!isDead)
        {
            if (player == null ||
                Vector3.Distance(transform.position, player.position) > detectionRange)
            {
                currentState = CoreState.Dormant;
                yield return new WaitForSeconds(0.25f);
                continue;
            }

            if (isAttacking || Time.time < nextActionTime)
            {
                yield return null;
                continue;
            }

            if (CanSummonNow())
            {
                bool summoned = SummonEnemies();
                nextSummonTime = Time.time + (summoned ? summonCooldown : 3f);
            }
            else if (Time.time >= nextBeamTime)
            {
                yield return BeamAttack();
                nextBeamTime = Time.time + beamCooldown;
            }
            else if (Time.time >= nextProjectileTime)
            {
                yield return ProjectileVolley();
                nextProjectileTime = Time.time + projectileCooldown;
            }
            else
            {
                yield return null;
                continue;
            }

            nextActionTime = Time.time + attackSpacing;
        }
    }

    private IEnumerator ProjectileVolley()
    {
        isAttacking = true;
        currentState = CoreState.ProjectileVolley;

        int count = Mathf.Max(1, projectileVolleyCount);
        for (int i = 0; i < count && !isDead; i++)
        {
            FireEnergyProjectile(GetVolleyAngle(i, count));
            if (i + 1 < count)
                yield return new WaitForSeconds(0.28f);
        }

        isAttacking = false;
    }

    private float GetVolleyAngle(int index, int count)
    {
        if (count <= 1)
            return 0f;

        float normalized = index / (float)(count - 1);
        return Mathf.Lerp(-projectileSpread, projectileSpread, normalized);
    }

    private void FireEnergyProjectile(float spreadAngle)
    {
        if (player == null)
            return;
        PlayOneShotSfx(ResolveClip(projectileSfx, Level3ProceduralSfx.GetOmegaProjectileClip), 0.85f, 0.92f, 1.08f);

        Vector3 origin = GetAttackOrigin();
        Vector3 target = player.position + Vector3.up * 0.8f;
        Vector3 direction = (target - origin).normalized;
        direction = Quaternion.AngleAxis(spreadAngle, Vector3.up) * direction;

        GameObject projectile = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        projectile.name = "OMEGA Energy Projectile";
        projectile.transform.position = origin;
        projectile.transform.localScale = Vector3.one * 0.38f;

        Collider projectileCollider = projectile.GetComponent<Collider>();
        if (projectileCollider != null)
            projectileCollider.enabled = false;

        Renderer projectileRenderer = projectile.GetComponent<Renderer>();
        if (projectileRenderer != null && energyMaterial != null)
            projectileRenderer.sharedMaterial = energyMaterial;

        TrailRenderer trail = projectile.AddComponent<TrailRenderer>();
        trail.time = 0.22f;
        trail.startWidth = 0.2f;
        trail.endWidth = 0.01f;
        trail.startColor = beamColor;
        trail.endColor = new Color(beamColor.r, beamColor.g, beamColor.b, 0f);
        trail.sharedMaterial = energyMaterial;

        OmegaEnergyProjectile behavior = projectile.AddComponent<OmegaEnergyProjectile>();
        behavior.Initialize(
            gameObject,
            direction,
            projectileDamage,
            projectileSpeed,
            projectileRange,
            0.18f);
    }

    private IEnumerator BeamAttack()
    {
        if (player == null)
            yield break;

        isAttacking = true;
        currentState = CoreState.ChargingBeam;
        beamDirection = DirectionToPlayer();
        SetBeamVisible(true, chargeColor, beamWidth * 0.35f);
        PlayBeamAudio(ResolveClip(beamChargeSfx, Level3ProceduralSfx.GetOmegaBeamChargeClip), false);

        float chargeEnd = Time.time + beamChargeDuration;
        while (Time.time < chargeEnd && player != null && !isDead)
        {
            AimBeamAtPlayer();
            UpdateBeam(false);
            yield return null;
        }

        if (player == null || isDead)
        {
            HideBeam();
            isAttacking = false;
            yield break;
        }

        currentState = CoreState.FiringBeam;
        SetBeamStyle(beamColor, beamWidth);
        PlayBeamAudio(ResolveClip(beamLoopSfx, Level3ProceduralSfx.GetOmegaBeamLoopClip), true);
        nextBeamDamageTime = Time.time;
        float beamEnd = Time.time + beamDuration;

        while (Time.time < beamEnd && player != null && !isDead)
        {
            AimBeamAtPlayer();
            UpdateBeam(true);
            yield return null;
        }

        HideBeam();
        isAttacking = false;
    }

    private bool SummonEnemies()
    {
        CleanupSummonedEnemies();
        if (summonedEnemies.Count >= maxSummonedAtOnce)
            return true;

        if (summonPrefabs == null || summonPrefabs.Length == 0)
        {
            Debug.LogWarning("OMEGA Core cannot summon: Summon Prefabs is empty.", this);
            return false;
        }

        currentState = CoreState.Summoning;
        int available = maxSummonedAtOnce - summonedEnemies.Count;
        int count = Mathf.Min(summonCount, available);
        bool spawnedAny = false;

        for (int i = 0; i < count; i++)
        {
            GameObject prefab = GetNextSummonPrefab();
            if (prefab == null)
            {
                Debug.LogWarning("OMEGA Core cannot summon: every Summon Prefabs entry is empty or invalid.", this);
                return false;
            }

            if (!TryGetSummonPosition(i, count, out Vector3 spawnPosition))
            {
                Debug.LogWarning("OMEGA Core could not find a nearby NavMesh position for a summoned enemy.", this);
                continue;
            }

            Vector3 facingDirection = player != null
                ? player.position - spawnPosition
                : Vector3.forward;
            facingDirection.y = 0f;
            Quaternion facing = facingDirection.sqrMagnitude > 0.001f
                ? Quaternion.LookRotation(facingDirection)
                : Quaternion.identity;

            GameObject minion = Instantiate(prefab, spawnPosition, facing);
            summonedEnemies.Add(minion);
            spawnedAny = true;
        }
        if (spawnedAny) PlayOneShotSfx(ResolveClip(summonSfx, Level3ProceduralSfx.GetOmegaSummonClip), 1f);
        return spawnedAny;
    }

    private GameObject GetNextSummonPrefab()
    {
        if (summonPrefabs == null || summonPrefabs.Length == 0)
            return null;

        for (int i = 0; i < summonPrefabs.Length; i++)
        {
            int index = summonPrefabIndex % summonPrefabs.Length;
            summonPrefabIndex++;
            if (summonPrefabs[index] != null)
                return summonPrefabs[index];
        }

        return null;
    }

    private bool TryGetSummonPosition(int summonIndex, int summonTotal, out Vector3 position)
    {
        for (int attempt = 0; attempt < 8; attempt++)
        {
            float angle = (360f / Mathf.Max(1, summonTotal)) * summonIndex
                + attempt * 45f
                + UnityEngine.Random.Range(-15f, 15f);
            Vector3 offset = Quaternion.Euler(0f, angle, 0f) * Vector3.forward * summonRadius;
            Vector3 candidate = transform.position + offset;

            if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, 6f, NavMesh.AllAreas) &&
                Vector3.Distance(hit.position, transform.position) >= 2.2f)
            {
                position = hit.position;
                return true;
            }
        }

        position = Vector3.zero;
        return false;
    }

    private void CleanupSummonedEnemies()
    {
        for (int i = summonedEnemies.Count - 1; i >= 0; i--)
        {
            if (summonedEnemies[i] == null)
                summonedEnemies.RemoveAt(i);
        }
    }

    private void CreateEnergyNodes()
    {
        CreateEnergySphere(
            "OmegaCoreShell",
            Vector3.zero,
            Vector3.one * 2.4f,
            coreMaterial);

        for (int i = 0; i < 4; i++)
        {
            GameObject node = CreateEnergySphere(
                "OmegaEnergyNode_" + i,
                Vector3.zero,
                Vector3.one * 0.34f,
                energyMaterial);

            orbitNodes.Add(new OrbitNode
            {
                transform = node.transform,
                radius = 1.35f + (i % 2) * 0.18f,
                height = (i % 2 == 0) ? 0.45f : -0.35f,
                phase = i * 90f,
                speed = (i % 2 == 0) ? 1f : -1.15f
            });
        }
    }

    private GameObject CreateEnergySphere(
        string objectName,
        Vector3 localPosition,
        Vector3 localScale,
        Material material)
    {
        GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        sphere.name = objectName;
        sphere.transform.SetParent(transform, false);
        sphere.transform.localPosition = localPosition;
        sphere.transform.localScale = localScale;

        Collider sphereCollider = sphere.GetComponent<Collider>();
        if (sphereCollider != null)
            sphereCollider.enabled = false;

        Renderer sphereRenderer = sphere.GetComponent<Renderer>();
        if (sphereRenderer != null && material != null)
            sphereRenderer.sharedMaterial = material;

        return sphere;
    }

    private void UpdateEnergyNodes()
    {
        foreach (OrbitNode node in orbitNodes)
        {
            if (node.transform == null)
                continue;

            float angle = (orbitAngle * node.speed + node.phase) * Mathf.Deg2Rad;
            node.transform.localPosition = new Vector3(
                Mathf.Cos(angle) * node.radius,
                node.height,
                Mathf.Sin(angle) * node.radius);
        }
    }

    private void CreateBeamRenderer()
    {
        GameObject beamObject = new GameObject("OmegaCoreBeam");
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

    private void SetBeamVisible(bool visible, Color color, float width)
    {
        if (beamRenderer == null)
            return;

        beamRenderer.enabled = visible;
        SetBeamStyle(color, width);
    }

    private void SetBeamStyle(Color color, float width)
    {
        if (beamRenderer == null)
            return;

        beamRenderer.startColor = Color.white;
        beamRenderer.endColor = Color.white;
        beamRenderer.startWidth = width;
        beamRenderer.endWidth = width * 0.65f;

        if (beamMaterialInstance != null)
        {
            beamMaterialInstance.SetColor("_BaseColor", color);
            beamMaterialInstance.SetColor("_Color", color);
            beamMaterialInstance.SetColor("_EmissionColor", color * 2f);
        }
    }

    private void UpdateBeam(bool dealDamage)
    {
        Vector3 origin = GetAttackOrigin();
        Vector3 end = origin + beamDirection * beamRange;
        bool didHit = TryGetBeamHit(origin, out RaycastHit hit);

        if (didHit)
        {
            end = hit.point;
            if (dealDamage && playerHealth != null &&
                hit.collider.GetComponentInParent<PlayerHealth>() == playerHealth &&
                Time.time >= nextBeamDamageTime)
            {
                playerHealth.TakeDamage(beamDamagePerSecond * beamDamageTick);
                nextBeamDamageTime = Time.time + beamDamageTick;
            }
        }

        beamRenderer.SetPosition(0, origin);
        beamRenderer.SetPosition(1, end);
    }

    private bool TryGetBeamHit(Vector3 origin, out RaycastHit firstHit)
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

    private void AimBeamAtPlayer()
    {
        if (player == null)
            return;

        Vector3 targetDirection = DirectionToPlayer();
        if (targetDirection.sqrMagnitude < 0.001f)
            return;

        if (beamDirection.sqrMagnitude < 0.001f)
            beamDirection = targetDirection;

        Quaternion current = Quaternion.LookRotation(beamDirection);
        Quaternion target = Quaternion.LookRotation(targetDirection);
        beamDirection = Quaternion.RotateTowards(
            current,
            target,
            beamTurnSpeed * Time.deltaTime) * Vector3.forward;
    }

    private Vector3 DirectionToPlayer()
    {
        return player == null
            ? transform.forward
            : (player.position + Vector3.up * 0.8f - GetAttackOrigin()).normalized;
    }

    private Vector3 GetAttackOrigin()
    {
        return transform.position + Vector3.up * 1.4f;
    }

    private void CreateBossHealthUI()
    {
        if (bossHealthCanvasPrefab == null)
            return;

        GameObject canvasObject = Instantiate(bossHealthCanvasPrefab);
        canvasObject.name = bossName + " Health Canvas";
        canvasObject.transform.localScale = Vector3.one;

        bossHealthUI = canvasObject.GetComponent<BossHealthUI>();
        if (bossHealthUI != null)
        {
            bossHealthUI.SetBossName(bossName);
            bossHealthUI.UpdateHealth(currentHealth, maxHealth);
            bossHealthUI.Show();
        }
    }

    private void FindPlayer()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject == null)
            return;

        player = playerObject.transform;
        playerHealth = playerObject.GetComponentInParent<PlayerHealth>();
    }

    private void HideBeam()
    {
        if (beamRenderer != null)
            beamRenderer.enabled = false;
        if (beamAudioSource != null && beamAudioSource.isPlaying) beamAudioSource.Stop();
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;
        currentState = CoreState.Dead;
        StopAllCoroutines();
        HideBeam();
        Level3ProceduralSfx.PlayOneShot3D(ResolveClip(deathSfx, Level3ProceduralSfx.GetOmegaDeathClip), transform.position, sfxVolume, 0.6f, 6f, audioMaxDistance);
        if (coreCollider != null)
            coreCollider.enabled = false;

        StartCoroutine(DeathRoutine());
    }

    private IEnumerator DeathRoutine()
    {
        if (bossHealthUI != null)
            bossHealthUI.Hide();

        yield return new WaitForSeconds(3f);

        if (bossHealthUI != null)
            Destroy(bossHealthUI.gameObject);

        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (beamMaterialInstance != null)
            Destroy(beamMaterialInstance);
    }

    private void SetupAudio()
    {
        oneShotAudioSource = CreateAudioSource();
        beamAudioSource = CreateAudioSource();
    }

    private AudioSource CreateAudioSource()
    {
        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0.7f;
        source.rolloffMode = AudioRolloffMode.Logarithmic;
        source.minDistance = 6f;
        source.maxDistance = audioMaxDistance;
        return source;
    }

    private AudioClip ResolveClip(AudioClip customClip, Func<AudioClip> defaultFactory)
    {
        if (customClip != null)
            return customClip;

        return useDefaultSfxWhenEmpty ? defaultFactory() : null;
    }

    private void PlayOneShotSfx(AudioClip clip, float volumeScale = 1f, float minPitch = 1f, float maxPitch = 1f)
    {
        if (oneShotAudioSource == null || clip == null || sfxVolume <= 0f)
            return;

        oneShotAudioSource.pitch = UnityEngine.Random.Range(minPitch, maxPitch);
        oneShotAudioSource.PlayOneShot(clip, sfxVolume * volumeScale);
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
}
