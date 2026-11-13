
using UnityEngine;

public class EnemyHealthBarUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RectTransform healthBarFill;

    private EnemyHealth enemyHealth;
    private Camera targetCamera;
    private float fullWidth;

    private void Awake()
    {
        fullWidth = healthBarFill.rect.width;
    }

    public void Initialize(EnemyHealth health)
    {
        enemyHealth = health;
        targetCamera = Camera.main;

        UpdateHealthBar();
    }

    private void LateUpdate()
    {
        if (enemyHealth == null)
            return;

        // 更新血條
        UpdateHealthBar();

        // 讓血條面向玩家 Camera
        if (targetCamera == null)
            targetCamera = Camera.main;

        if (targetCamera != null)
        {
            transform.rotation =
                targetCamera.transform.rotation;
        }
    }

    private void UpdateHealthBar()
    {
        if (enemyHealth == null)
            return;

        float ratio = Mathf.Clamp01(
            enemyHealth.CurrentHealth / enemyHealth.MaxHealth
        );

        healthBarFill.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Horizontal,
            fullWidth * ratio
        );
    }
}
