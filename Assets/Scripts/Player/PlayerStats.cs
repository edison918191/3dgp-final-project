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

    private float damageBonus;

    public float DamageBonus => damageBonus;

    private void Awake()
    {
        if (playerExperience == null)
            playerExperience = GetComponent<PlayerExperience>();

        if (playerHealth == null)
            playerHealth = GetComponent<PlayerHealth>();

        if (playerStamina == null)
            playerStamina = GetComponent<PlayerStamina>();

        // 支援 Starting Level 大於 1 的情況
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
            playerHealth.IncreaseMaxHealth(healthPerLevel);

        if (playerStamina != null)
            playerStamina.IncreaseMaxStamina(staminaPerLevel);

        damageBonus = Mathf.Max(0, newLevel - 1) * damagePerLevel;

        Debug.Log(
            $"Player Stats upgraded! Level: {newLevel}, " +
            $"Damage Bonus: +{damageBonus}"
        );
    }
}