
using UnityEngine;

public class PlayerStaminaUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerStamina playerStamina;
    [SerializeField] private RectTransform staminaBarFill;

    private float fullWidth;

    private void Awake()
    {
        fullWidth = staminaBarFill.rect.width;
    }

    private void OnEnable()
    {
        if (playerStamina == null)
            return;

        playerStamina.OnStaminaChanged += UpdateStaminaBar;

        UpdateStaminaBar(
            playerStamina.CurrentStamina,
            playerStamina.MaxStamina
        );
    }

    private void Start()
    {
        if (playerStamina != null)
        {
            UpdateStaminaBar(
                playerStamina.CurrentStamina,
                playerStamina.MaxStamina
            );
        }
    }

    private void OnDisable()
    {
        if (playerStamina != null)
            playerStamina.OnStaminaChanged -= UpdateStaminaBar;
    }

    private void UpdateStaminaBar(float current, float max)
    {
        float ratio = max > 0f
            ? Mathf.Clamp01(current / max)
            : 0f;

        staminaBarFill.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Horizontal,
            fullWidth * ratio
        );
    }
}
