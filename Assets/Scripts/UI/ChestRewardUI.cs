
using System.Collections;
using TMPro;
using UnityEngine;

public class ChestRewardUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject rewardPanel;
    [SerializeField] private TMP_Text rewardItemText;
    [SerializeField] private CanvasGroup canvasGroup;

    [Header("Settings")]
    [SerializeField] private float displayDuration = 3f;
    [SerializeField] private float fadeDuration = 0.5f;

    private Coroutine rewardCoroutine;

    private void Awake()
    {
        rewardPanel.SetActive(false);
    }

    public void ShowReward(string rewardName)
    {
        if (rewardCoroutine != null)
        {
            StopCoroutine(rewardCoroutine);
        }

        rewardPanel.SetActive(true);
        rewardItemText.text = $"Obtained: {rewardName}";
        canvasGroup.alpha = 1f;

        rewardCoroutine = StartCoroutine(HideRewardRoutine());
    }

    private IEnumerator HideRewardRoutine()
    {
        yield return new WaitForSeconds(displayDuration);

        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            canvasGroup.alpha =
                1f - Mathf.Clamp01(elapsed / fadeDuration);

            yield return null;
        }

        canvasGroup.alpha = 0f;
        rewardPanel.SetActive(false);
        rewardCoroutine = null;
    }
}
