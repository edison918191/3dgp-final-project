
using UnityEngine;
using TMPro;

public class PlayerExperienceUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerExperience playerExperience;
    [SerializeField] private RectTransform xpBarFill;
    [SerializeField] private TMP_Text levelText;

    private float fullWidth;

    private void Awake()
    {
        fullWidth = xpBarFill.rect.width;
    }

    private void OnEnable()
    {
        if (playerExperience == null)
            return;

        playerExperience.OnXPChanged += UpdateXPBar;
        playerExperience.OnLevelUp += UpdateLevel;

        UpdateXPBar(
            playerExperience.CurrentXP,
            playerExperience.RequiredXP
        );

        UpdateLevel(playerExperience.CurrentLevel);
    }

    private void OnDisable()
    {
        if (playerExperience == null)
            return;

        playerExperience.OnXPChanged -= UpdateXPBar;
        playerExperience.OnLevelUp -= UpdateLevel;
    }

    private void UpdateXPBar(int currentXP, int requiredXP)
    {
        float ratio = requiredXP > 0
            ? Mathf.Clamp01((float)currentXP / requiredXP)
            : 0f;

        xpBarFill.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Horizontal,
            fullWidth * ratio
        );
    }

    private void UpdateLevel(int level)
    {
        levelText.text = level.ToString();
    }
}
