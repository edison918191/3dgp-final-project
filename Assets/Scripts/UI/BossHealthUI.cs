
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BossHealthUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_Text bossNameText;
    [SerializeField] private RectTransform healthBarFill;

    private float fullWidth;

    private void Awake()
    {
        if (healthBarFill != null)
        {
            fullWidth = healthBarFill.rect.width;
        }
    }

    public void SetBossName(string bossName)
    {
        if (bossNameText != null)
        {
            bossNameText.text = bossName;
        }
    }

    public void UpdateHealth(float currentHealth, float maxHealth)
    {
        if (healthBarFill == null)
            return;

        float healthPercent = maxHealth > 0f
            ? Mathf.Clamp01(currentHealth / maxHealth)
            : 0f;

        healthBarFill.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Horizontal,
            fullWidth * healthPercent
        );
    }

    public void Show()
    {
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
