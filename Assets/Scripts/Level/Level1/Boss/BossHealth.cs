
using System.Collections;
using UnityEngine;

public class BossHealth : MonoBehaviour, IDamageable
{
    [Header("Boss Health")]
    [SerializeField] private float maxHealth = 500f;

    [Header("References")]
    [SerializeField] private BossController bossController;
    [SerializeField] private BossHealthUI bossHealthUI;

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
        }
    }

    private void Die()
    {
        if (IsDead)
            return;

        IsDead = true;

        Debug.Log("Boss Defeated!");

        if (bossController != null)
        {
            bossController.Die();
        }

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
