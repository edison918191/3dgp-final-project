
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class DamageScreenEffect : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerHealth playerHealth;

    [Header("Damage Flash")]
    [SerializeField] private float maxAlpha = 0.8f;
    [SerializeField] private float fadeDuration = 0.4f;

    private CanvasGroup canvasGroup;
    private Coroutine fadeCoroutine;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();

        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = false;
        canvasGroup.interactable = false;
    }

    private void Start()
    {
        if (playerHealth == null)
        {
            playerHealth = FindFirstObjectByType<PlayerHealth>();
        }

        if (playerHealth != null)
        {
            playerHealth.OnDamaged += PlayDamageEffect;
        }
        else
        {
            Debug.LogError("DamageScreenEffect 找不到 PlayerHealth！");
        }
    }

    private void OnDestroy()
    {
        if (playerHealth != null)
        {
            playerHealth.OnDamaged -= PlayDamageEffect;
        }
    }

    public void PlayDamageEffect()
    {
        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
        }

        fadeCoroutine = StartCoroutine(FadeDamage());
    }

    private IEnumerator FadeDamage()
    {
        canvasGroup.alpha = maxAlpha;

        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            canvasGroup.alpha = Mathf.Lerp(
                maxAlpha,
                0f,
                Mathf.Clamp01(elapsed / fadeDuration)
            );

            yield return null;
        }

        canvasGroup.alpha = 0f;
        fadeCoroutine = null;
    }
}
