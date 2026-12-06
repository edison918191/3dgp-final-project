
using System.Collections;
using UnityEngine;

public class BossHealth : MonoBehaviour, IDamageable
{
    [Header("Boss Health")]
    [SerializeField] private float maxHealth = 500f;

    [Header("References")]
    [SerializeField] private BossController bossController;
    [SerializeField] private BossHealthUI bossHealthUI;

    [Header("Boss BGM")]
    [SerializeField] private AudioSource backgroundMusic;

    [Header("Boss Death Audio")]
    [SerializeField] private AudioClip deathSound;
    [SerializeField, Range(0f, 1f)] private float deathSoundVolume = 1f;

    [Header("Boss Information")]
    [SerializeField] private string bossName =
        "Factory Guardian — The Fallen Warden";

    [Header("Death Settings")]
    [SerializeField] private float deathUIHideDelay = 3f;

    public float CurrentHealth { get; private set; }
    public float MaxHealth => maxHealth;
    public bool IsDead { get; private set; }

    private void Awake()
    {
        CurrentHealth = maxHealth;

        if (bossController == null)
        {
            bossController = GetComponent<BossController>();
        }
    }

    private void Start()
    {
        if (bossHealthUI != null)
        {
            bossHealthUI.SetBossName(bossName);
            bossHealthUI.UpdateHealth(CurrentHealth, maxHealth);
        }
    }

    public void TakeDamage(float damage, GameObject attacker)
    {
        if (IsDead || damage <= 0f)
            return;

        // Boss is invincible during phase transition
        if (bossController != null && bossController.IsInvincible)
            return;

        CurrentHealth = Mathf.Max(
            CurrentHealth - damage,
            0f
        );

        Debug.Log($"Boss HP: {CurrentHealth}/{maxHealth}");

        if (bossHealthUI != null)
        {
            bossHealthUI.UpdateHealth(CurrentHealth, maxHealth);
        }

        if (CurrentHealth <= 0f)
        {
            Die();
            return;
        }

        // Check whether Phase 2 should start
        if (bossController != null)
        {
            bossController.CheckPhaseTransition(CurrentHealth, maxHealth);
        }
    }

    
    
    private void Die()
    {
        if (IsDead)
            return;

        IsDead = true;

        Debug.Log("Boss Defeated!");

        // 停止 Boss BGM
        if (backgroundMusic != null)
        {
            backgroundMusic.Stop();
        }

        // 播放 Boss 死亡音效（2D）
        if (deathSound != null)
        {
            GameObject soundObject = new GameObject("BossDeathSound");

            AudioSource source = soundObject.AddComponent<AudioSource>();

            source.clip = deathSound;
            source.volume = deathSoundVolume;
            source.spatialBlend = 0f; // 2D 音效
            source.playOnAwake = false;

            source.Play();

            Destroy(soundObject, deathSound.length + 0.1f);

            Debug.Log("Boss Death Sound Played!");
        }
        else
        {
            Debug.LogWarning("Boss Death Sound is not assigned!");
        }

        // 執行原本的 Boss 死亡邏輯
        if (bossController != null)
        {
            bossController.Die();
        }

        // 3 秒後隱藏 Boss 血條
        StartCoroutine(HideUIAfterDelay());
    }



    private IEnumerator HideUIAfterDelay()
    {
        yield return new WaitForSeconds(deathUIHideDelay);

        if (bossHealthUI != null)
        {
            bossHealthUI.Hide();
        }
    }
}
