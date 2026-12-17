using System;
using UnityEngine;

/// <summary>
/// Receives damage on a child collider and forwards it to the parent
/// EnemyHealth while the energy shield is active.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(Collider))]
public class EnergyShieldDamageReceiver : MonoBehaviour, IDamageable
{
    [Header("Shield Cycle")]
    [SerializeField, Min(0.1f)] private float activationInterval = 5f;
    [SerializeField, Min(0.1f)] private float activeDuration = 3f;
    [SerializeField, Range(0f, 1f)] private float damageMultiplier = 0.5f;
    [SerializeField] private GameObject shieldVisual;

    [Header("Audio (Leave empty to use default procedural SFX)")]
    [SerializeField] private bool useDefaultSfxWhenEmpty = true;
    [SerializeField] private AudioClip shieldActivateSfx;
    [SerializeField] private AudioClip shieldHitSfx;
    [SerializeField, Range(0f, 1f)] private float sfxVolume = 0.65f;
    [SerializeField, Min(1f)] private float audioMaxDistance = 30f;

    private const float HitSfxCooldown = 0.06f;

    private EnemyHealth enemyHealth;
    private AudioSource sfxSource;
    private float nextActivationTime;
    private float shieldEndTime;
    private float nextHitSfxTime;

    public bool IsShieldActive { get; private set; }

    private void Awake()
    {
        enemyHealth = GetComponentInParent<EnemyHealth>();
        activationInterval = Mathf.Max(0.1f, activationInterval);
        activeDuration = Mathf.Clamp(activeDuration, 0.1f, activationInterval);
        damageMultiplier = Mathf.Clamp01(damageMultiplier);

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.spatialBlend = 1f;
        sfxSource.rolloffMode = AudioRolloffMode.Logarithmic;
        sfxSource.minDistance = 3.5f;
        sfxSource.maxDistance = audioMaxDistance;

        if (shieldVisual != null)
            shieldVisual.SetActive(false);
    }

    private void OnEnable()
    {
        nextActivationTime = Time.time + activationInterval;
    }

    private void OnDisable()
    {
        SetShieldActive(false);
    }

    private void Update()
    {
        if (enemyHealth == null || enemyHealth.IsDead)
        {
            SetShieldActive(false);
            return;
        }

        if (IsShieldActive)
        {
            if (Time.time >= shieldEndTime)
            {
                SetShieldActive(false);
                nextActivationTime += activationInterval;
            }

            return;
        }

        if (Time.time >= nextActivationTime)
        {
            shieldEndTime = Time.time + activeDuration;
            SetShieldActive(true);
        }
    }

    public void TakeDamage(float damage, GameObject attacker)
    {
        if (enemyHealth == null)
        {
            Debug.LogError($"{name}: Parent EnemyHealth is missing.", this);
            return;
        }

        bool wasDead = enemyHealth.IsDead;
        float adjustedDamage = IsShieldActive
            ? damage * damageMultiplier
            : damage;

        enemyHealth.TakeDamage(adjustedDamage, attacker);

        if (!wasDead && IsShieldActive && damage > 0f && Time.time >= nextHitSfxTime)
        {
            nextHitSfxTime = Time.time + HitSfxCooldown;
            PlaySfx(ResolveClip(shieldHitSfx, Level3ProceduralSfx.GetEnergyShieldHitClip), 0.95f, 0.92f, 1.12f);
        }
    }

    private void SetShieldActive(bool active)
    {
        if (IsShieldActive == active)
            return;

        IsShieldActive = active;

        if (shieldVisual != null)
            shieldVisual.SetActive(active);

        if (active)
        {
            PlaySfx(ResolveClip(shieldActivateSfx, Level3ProceduralSfx.GetEnergyShieldActivateClip), 0.85f, 0.96f, 1.04f);
        }
    }

    private AudioClip ResolveClip(AudioClip customClip, Func<AudioClip> defaultFactory)
    {
        if (customClip != null)
            return customClip;

        return useDefaultSfxWhenEmpty ? defaultFactory() : null;
    }

    private void PlaySfx(AudioClip clip, float volumeScale = 1f, float minPitch = 1f, float maxPitch = 1f)
    {
        if (sfxSource == null || clip == null || sfxVolume <= 0f)
            return;

        sfxSource.pitch = UnityEngine.Random.Range(minPitch, maxPitch);
        sfxSource.PlayOneShot(clip, sfxVolume * volumeScale);
    }
}