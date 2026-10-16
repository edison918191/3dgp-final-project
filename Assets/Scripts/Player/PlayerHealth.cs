
using UnityEngine;
using System;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    [Header("Health Settings")]
    [SerializeField] private float maxHealth = 100f;

    [SerializeField] private float currentHealth;
    private bool isDead;

    // 提供其他 Script 讀取生命值
    public float MaxHealth => maxHealth;
    public float CurrentHealth => currentHealth;
    public bool IsDead => isDead;

    // 血量改變時通知 UI
    public event Action<float, float> OnHealthChanged;

    // 玩家死亡時通知其他系統
    public event Action OnDied;

    private void Awake()
    {
        maxHealth = Mathf.Max(1f, maxHealth);
        currentHealth = maxHealth;
    }

    private void Start()
    {
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public void TakeDamage(float damage)
    {
        if (isDead || damage <= 0f)
            return;

        currentHealth = Mathf.Max(
            currentHealth - damage,
            0f
        );

        Debug.Log(
            $"Player took {damage} damage. " +
            $"Health: {currentHealth}/{maxHealth}"
        );

        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    public void Heal(float amount)
    {
        if (isDead || amount <= 0f)
            return;

        currentHealth = Mathf.Min(
            currentHealth + amount,
            maxHealth
        );

        Debug.Log(
            $"Player healed {amount}. " +
            $"Health: {currentHealth}/{maxHealth}"
        );

        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public void IncreaseMaxHealth(float amount)
    {
        if (isDead || amount <= 0f)
            return;

        maxHealth += amount;

        // 升級時，同時增加目前 HP
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);

        Debug.Log(
            $"Max HP increased by {amount}. " +
            $"Health: {currentHealth}/{maxHealth}"
        );

        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

        Debug.Log("Player Died!");

        OnDied?.Invoke();
    }

    public void TakeDamage(float damage, GameObject attacker)
    {
        TakeDamage(damage);
    }
}
