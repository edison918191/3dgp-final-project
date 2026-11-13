
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BossHealthUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_Text bossNameText;
    [SerializeField] private RectTransform healthBarFill;

    [Header("Boss Battle Music")]
    [SerializeField] private AudioSource backgroundMusic;
    [SerializeField] private AudioClip bossBGM;
    [SerializeField, Range(0f, 1f)] private float bossBGMVolume = 0.3f;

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

        // Boss 血條出現時切換 Boss BGM
        if (backgroundMusic != null && bossBGM != null)
        {
            if (backgroundMusic.clip != bossBGM ||
                !backgroundMusic.isPlaying)
            {
                backgroundMusic.Stop();
                backgroundMusic.clip = bossBGM;
                backgroundMusic.volume = bossBGMVolume;
                backgroundMusic.loop = true;
                backgroundMusic.Play();
            }
        }
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
