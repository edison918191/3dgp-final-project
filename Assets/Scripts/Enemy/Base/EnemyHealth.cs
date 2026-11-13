
using System;
using UnityEngine;

public class EnemyHealth : MonoBehaviour, IDamageable
{
    [Header("Health")]
    [SerializeField] private float maxHealth = 100f;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip hurtSound;

    [Header("Health Bar")]
    [SerializeField] private bool showHealthBar = true;
    [SerializeField] private EnemyHealthBarUI healthBarPrefab;
    [SerializeField] private float healthBarOffset = 0.3f;

    private float currentHealth;
    private bool isDead;

    private EnemyHealthBarUI healthBarInstance;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public bool IsDead => isDead;

    public event Action<GameObject> OnDied;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    private void Start()
    {
        CreateHealthBar();
    }

    private void CreateHealthBar()
    {
        if (!showHealthBar || healthBarPrefab == null)
            return;

        healthBarInstance = Instantiate(
            healthBarPrefab,
            transform
        );

        float height = 2f;

        // 根據敵人 Collider 計算頭頂高度
        Collider[] colliders =
            GetComponentsInChildren<Collider>();

        if (colliders.Length > 0)
        {
            float highestPoint = float.NegativeInfinity;

            foreach (Collider col in colliders)
            {
                if (col.isTrigger)
                    continue;

                highestPoint = Mathf.Max(
                    highestPoint,
                    col.bounds.max.y
                );
            }

            if (highestPoint != float.NegativeInfinity)
            {
                height = highestPoint - transform.position.y;
            }
        }

        healthBarInstance.transform.localPosition =
            new Vector3(0f, height + healthBarOffset, 0f);

        healthBarInstance.Initialize(this);
    }

    public void TakeDamage(float damage, GameObject attacker)
    {
        if (isDead || damage <= 0f)
            return;

        currentHealth = Mathf.Max(0f, currentHealth - damage);

        // 播放受傷音效
        if (currentHealth > 0f &&
            audioSource != null &&
            hurtSound != null)
        {
            audioSource.PlayOneShot(hurtSound);
        }

        Debug.Log($"{name} HP: {currentHealth}");

        if (currentHealth <= 0f)
        {
            Die(attacker);
        }
    }

    private void Die(GameObject attacker)
    {
        if (isDead)
            return;

        isDead = true;

        OnDied?.Invoke(attacker);

        Debug.Log($"{name} defeated!");

        Destroy(gameObject);
    }
}
