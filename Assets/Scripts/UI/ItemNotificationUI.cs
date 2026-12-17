
using System.Collections;
using TMPro;
using UnityEngine;

public class ItemNotificationUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CanvasGroup obtainPanel;
    [SerializeField] private CanvasGroup usedPanel;
    [SerializeField] private TMP_Text itemObtainText;
    [SerializeField] private TMP_Text itemUsedText;

    [Header("Settings")]
    [SerializeField] private float displayDuration = 3f;
    [SerializeField] private float fadeDuration = 0.5f;

    private Coroutine obtainCoroutine;
    private Coroutine usedCoroutine;

    private void Awake()
    {
        obtainPanel.gameObject.SetActive(false);
        usedPanel.gameObject.SetActive(false);
    }

    public void ShowNotification(string rewardName, bool obtain = true, int amount = 1)
    {
        if (obtain)
        {
            if (obtainCoroutine != null)
            {
                StopCoroutine(obtainCoroutine);
            }
        }
        else
        {
            if (usedCoroutine != null)
            {
                StopCoroutine(usedCoroutine);
            }
        }

        if (obtain)
        {
            obtainPanel.gameObject.SetActive(true);
            itemObtainText.text = $"{rewardName} {amount}x";
            obtainPanel.alpha = 1f;
            obtainCoroutine = StartCoroutine(HideNotificationUI(true));
        }
        else
        {
            usedPanel.gameObject.SetActive(true);
            itemUsedText.text = $"{rewardName} {amount}x";
            usedPanel.alpha = 1f;
            usedCoroutine = StartCoroutine(HideNotificationUI(false));
        }
    }

    private IEnumerator HideNotificationUI(bool obtain)
    {
        yield return new WaitForSeconds(displayDuration);

        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            if (obtain)
            {
                obtainPanel.alpha =
                1f - Mathf.Clamp01(elapsed / fadeDuration);
            }
            else
            {
                usedPanel.alpha =
                1f - Mathf.Clamp01(elapsed / fadeDuration);
            }
            
            yield return null;
        }
        
        if (obtain)
        {
            obtainPanel.alpha = 0f;
            obtainPanel.gameObject.SetActive(false);
            obtainCoroutine = null;
        }
        else
        {
            usedPanel.alpha = 0f;
            usedPanel.gameObject.SetActive(false);
            usedCoroutine = null;
        }
    }
}