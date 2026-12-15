using System;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(FactoryRangedAI))]
[RequireComponent(typeof(EnemyHealth))]
public class EnergySoldierAudio : MonoBehaviour
{
    [Header("Audio (Leave empty to use default procedural SFX)")]
    [SerializeField] private bool useDefaultSfxWhenEmpty = true;
    [SerializeField] private AudioClip shotSfx;
    [SerializeField] private AudioClip deathSfx;
    [SerializeField, Range(0f, 1f)] private float sfxVolume = 0.65f;
    [SerializeField, Min(1f)] private float audioMaxDistance = 35f;

    private FactoryRangedAI rangedAI;
    private EnemyHealth enemyHealth;
    private AudioSource sfxSource;
    private FactoryRangedAI.EnemyState lastState;

    private void Awake()
    {
        rangedAI = GetComponent<FactoryRangedAI>();
        enemyHealth = GetComponent<EnemyHealth>();

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.spatialBlend = 1f;
        sfxSource.rolloffMode = AudioRolloffMode.Logarithmic;
        sfxSource.minDistance = 4f;
        sfxSource.maxDistance = audioMaxDistance;
    }

    private void OnEnable()
    {
        if (enemyHealth != null)
            enemyHealth.OnDied += HandleDeath;

        if (rangedAI != null)
            lastState = rangedAI.CurrentState;
    }

    private void OnDisable()
    {
        if (enemyHealth != null)
            enemyHealth.OnDied -= HandleDeath;
    }

    private void LateUpdate()
    {
        if (rangedAI == null)
            return;

        FactoryRangedAI.EnemyState current = rangedAI.CurrentState;
        if (lastState == FactoryRangedAI.EnemyState.Attack &&
            current == FactoryRangedAI.EnemyState.Cooldown)
        {
            PlaySfx(ResolveClip(shotSfx, Level3ProceduralSfx.GetEnergySoldierShotClip), 1f, 0.92f, 1.08f);
        }

        lastState = current;
    }

    private void HandleDeath(GameObject attacker)
    {
        AudioClip clip = ResolveClip(deathSfx, Level3ProceduralSfx.GetEnergySoldierDeathClip);
        Level3ProceduralSfx.PlayOneShot3D(clip, transform.position, sfxVolume, 1f, 4f, audioMaxDistance);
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