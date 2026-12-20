
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerExperience playerExperience;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerStamina playerStamina;

    [Header("Level Up Bonuses")]
    [SerializeField] private float healthPerLevel = 10f;
    [SerializeField] private float staminaPerLevel = 5f;
    [SerializeField] private float damagePerLevel = 5f;
    [SerializeField] private float staminaRegenPerLevel = 5f;
    [SerializeField] private float medkitHealingPerLevel = 5f;

    [Header("Energy Core Bonus")]
    [SerializeField] private float energyHealthBonus = 200f;

    private float damageBonus;
    private bool energyBoostActivated = false;

    public float DamageBonus => damageBonus;

    private void Awake()
    {
        if (playerExperience == null)
            playerExperience = GetComponent<PlayerExperience>();

        if (playerHealth == null)
            playerHealth = GetComponent<PlayerHealth>();

        if (playerStamina == null)
            playerStamina = GetComponent<PlayerStamina>();

        if (playerExperience != null)
        {
            damageBonus = Mathf.Max(
                0,
                playerExperience.CurrentLevel - 1
            ) * damagePerLevel;
        }
    }

    private void OnEnable()
    {
        if (playerExperience != null)
            playerExperience.OnLevelUp += HandleLevelUp;
    }

    private void OnDisable()
    {
        if (playerExperience != null)
            playerExperience.OnLevelUp -= HandleLevelUp;
    }

    private void HandleLevelUp(int newLevel)
    {
        if (playerHealth != null)
        {
            // 1. 提升最大生命值
            playerHealth.IncreaseMaxHealth(healthPerLevel);

            // 5. 提升醫療包治療量
            playerHealth.IncreaseMedkitHealAmount(
                medkitHealingPerLevel
            );
        }

        if (playerStamina != null)
        {
            // 2. 提升最大體力
            playerStamina.IncreaseMaxStamina(staminaPerLevel);

            // 4. 提升體力恢復速度
            playerStamina.IncreaseRegenRate(
                staminaRegenPerLevel
            );
        }

        // 3. 提升攻擊傷害
        damageBonus = Mathf.Max(
            0, newLevel - 1
        ) * damagePerLevel;

        Debug.Log(
            $"Player Stats upgraded! Level: {newLevel}, " +
            $"Damage Bonus: +{damageBonus}"
        );
    }

    // 能源平台：增加最大生命值
    public void ActivateEnergyHealthBoost()
    {
        if (energyBoostActivated || playerHealth == null)
            return;

        energyBoostActivated = true;

        playerHealth.IncreaseMaxHealth(energyHealthBonus);

        Debug.Log(
            $"Energy Boost Activated! Max HP +{energyHealthBonus}"
        );
    }
}
