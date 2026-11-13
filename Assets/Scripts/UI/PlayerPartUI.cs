
using UnityEngine;
using TMPro;

public class PlayerPartUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private LevelManager levelManager;
    [SerializeField] private TMP_Text partCountText;

    private void OnEnable()
    {
        if (levelManager == null)
            return;

        levelManager.OnPartCountChanged += UpdatePartCount;

        UpdatePartCount(
            levelManager.CollectedParts,
            levelManager.RequiredParts
        );
    }

    private void Start()
    {
        if (levelManager != null)
        {
            UpdatePartCount(
                levelManager.CollectedParts,
                levelManager.RequiredParts
            );
        }
    }

    private void OnDisable()
    {
        if (levelManager != null)
        {
            levelManager.OnPartCountChanged -= UpdatePartCount;
        }
    }

    private void UpdatePartCount(int collected, int required)
    {
        partCountText.text = $"{collected} / {required}";
    }
}
