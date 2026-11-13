
using UnityEngine;

public class PlayerHealthUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private RectTransform healthBarFill;

    private float fullWidth;

    private void Awake()
    {
        fullWidth = healthBarFill.rect.width;
    }

    private void OnEnable()
    {
        if (playerHealth == null)
            return;

        playerHealth.OnHealthChanged += UpdateHealthBar;

        UpdateHealthBar(
            playerHealth.CurrentHealth,
            playerHealth.MaxHealth
        );
    }

    private void OnDisable()
    {
        if (playerHealth != null)
            playerHealth.OnHealthChanged -= UpdateHealthBar;
    }

    private void UpdateHealthBar(float current, float max)
    {
        float ratio = Mathf.Clamp01(current / max);

        healthBarFill.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Horizontal,
            fullWidth * ratio
        );
    }
}
