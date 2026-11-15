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

    private EnemyHealth enemyHealth;
    private float nextActivationTime;
    private float shieldEndTime;

    public bool IsShieldActive { get; private set; }

    private void Awake()
    {
        enemyHealth = GetComponentInParent<EnemyHealth>();
        activationInterval = Mathf.Max(0.1f, activationInterval);
        activeDuration = Mathf.Clamp(activeDuration, 0.1f, activationInterval);
        damageMultiplier = Mathf.Clamp01(damageMultiplier);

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

        float adjustedDamage = IsShieldActive
            ? damage * damageMultiplier
            : damage;

        enemyHealth.TakeDamage(adjustedDamage, attacker);
    }

    private void SetShieldActive(bool active)
    {
        if (IsShieldActive == active)
            return;

        IsShieldActive = active;

        if (shieldVisual != null)
            shieldVisual.SetActive(active);
    }
}
