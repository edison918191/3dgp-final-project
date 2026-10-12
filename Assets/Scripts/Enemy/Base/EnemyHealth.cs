
using System;
using UnityEngine;

public class EnemyHealth : MonoBehaviour, IDamageable
{
    [Header("Health")]
    [SerializeField] private float maxHealth = 100f;

    private float currentHealth;
    private bool isDead;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public bool IsDead => isDead;

    public event Action<GameObject> OnDied;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage, GameObject attacker)
    {
        if (isDead || damage <= 0f)
            return;

        currentHealth = Mathf.Max(0f, currentHealth - damage);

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
