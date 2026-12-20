
using UnityEngine;
using System;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    [Header("Health Settings")]
    [SerializeField] private float maxHealth = 100f;

    [SerializeField] private float currentHealth;
    private bool isDead;

    [Header("Auto Medkit Settings")]
    [SerializeField] private float autoHealThreshold = 30f;
    [SerializeField] private float medkitHealAmount = 50f;

    private PlayerMedkitInventory medkitInventory;

    [Header("Medkit Healing Effect")]
    [SerializeField] private ParticleSystem medkitHealingEffect;
    [SerializeField] private Vector3 healingEffectOffset = Vector3.zero;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip hurtSound;
    [SerializeField] private AudioClip deathSound;

    public float MaxHealth => maxHealth;
    public float CurrentHealth => currentHealth;
    public bool IsDead => isDead;

    public event Action<float, float> OnHealthChanged;
    public event Action OnDamaged;
    public event Action OnDied;

    private void Awake()
    {
        maxHealth = Mathf.Max(1f, maxHealth);
        currentHealth = maxHealth;

        medkitInventory = GetComponent<PlayerMedkitInventory>();
    }

    private void Start()
    {
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public void TakeDamage(float damage)
    {
        if (isDead || damage <= 0f)
            return;

        currentHealth = Mathf.Max(currentHealth - damage, 0f);

        // 通知受傷特效
        OnDamaged?.Invoke();

        // 播放玩家受傷音效
        if (currentHealth > 0f &&
            audioSource != null &&
            hurtSound != null)
        {
            audioSource.PlayOneShot(hurtSound);
        }

        Debug.Log(
            $"Player took {damage} damage. " +
            $"Health: {currentHealth}/{maxHealth}"
        );

        // 先檢查是否需要自動使用補血包
        TryAutoUseMedkit();

        // 通知 UI 更新最終血量
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        // 補血後仍然沒有 HP 才死亡
        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    private void TryAutoUseMedkit()
    {
        if (medkitInventory == null)
            return;

        if (currentHealth > autoHealThreshold)
            return;

        if (medkitHealAmount <= 0f)
            return;

        if (!medkitInventory.TryUseMedkit())
            return;

        float healthBeforeHealing = currentHealth;

        currentHealth = Mathf.Min(
            currentHealth + medkitHealAmount,
            maxHealth
        );

        Debug.Log(
            $"Auto Medkit activated! " +
            $"Health: {currentHealth}/{maxHealth}"
        );

        // 成功恢復 HP 後，播放治療粒子
        if (currentHealth > healthBeforeHealing)
        {
            PlayMedkitHealingEffect();
        }
    }

    private void PlayMedkitHealingEffect()
    {
        if (medkitHealingEffect == null)
            return;

        // 在玩家身上建立特效，讓粒子跟隨玩家移動
        ParticleSystem effect = Instantiate(
            medkitHealingEffect,
            transform
        );

        effect.transform.localPosition = healingEffectOffset;
        effect.transform.localRotation = Quaternion.identity;

        // 只播放一次，不連續循環
        effect.Play();

        // 等待粒子播放完畢後自動刪除
        float lifetime = effect.main.duration +
                         effect.main.startLifetime.constantMax;

        Destroy(effect.gameObject, lifetime + 0.5f);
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

        currentHealth = Mathf.Min(
            currentHealth + amount,
            maxHealth
        );

        Debug.Log(
            $"Max HP increased by {amount}. " +
            $"Health: {currentHealth}/{maxHealth}"
        );

        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public void IncreaseMedkitHealAmount(float amount)
    {
        if (isDead || amount <= 0f)
            return;

        medkitHealAmount += amount;

        Debug.Log(
            $"Medkit healing increased by {amount}. " +
            $"Current healing amount: {medkitHealAmount}"
        );
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

        Debug.Log("Player Died!");

        // 播放玩家死亡音效
        if (audioSource != null && deathSound != null)
        {
            audioSource.PlayOneShot(deathSound);
        }

        OnDied?.Invoke();
    }

    public void TakeDamage(float damage, GameObject attacker)
    {
        TakeDamage(damage);
    }
}
