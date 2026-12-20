using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelEndUIManager : MonoBehaviour
{
    public static LevelEndUIManager Instance { get; private set; }

    [Header("Panels")]
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private GameObject defeatPanel;

    [Header("Optional Texts")]
    [SerializeField] private TMP_Text victorySubtitleText;
    [SerializeField] private TMP_Text defeatSubtitleText;

    [Header("Optional Buttons")]
    [SerializeField] private Button nextLevelButton;
    [SerializeField] private Button victoryMainMenuButton;
    [SerializeField] private Button defeatMainMenuButton;

    [Header("Scene Navigation (Per Level)")]
    [Tooltip("留空會自動隱藏「下一關」按鈕（例如最後一關 Level 3）")]
    [SerializeField] private string nextSceneName = "";
    [Tooltip("留空會自動隱藏「回主選單」按鈕")]
    [SerializeField] private string mainMenuSceneName = "";

    [Header("Timing & Behavior")]
    [SerializeField, Min(0f)] private float victoryDelay = 1.5f;
    [SerializeField, Min(0f)] private float defeatDelay = 3.0f;
    [SerializeField] private bool pauseGameOnEnd = true;
    [SerializeField] private bool unlockCursorOnEnd = true;

    [Header("Auto Disable Controls On End (Cross-Level)")]
    [SerializeField] private bool autoDisablePlayerControls = true;
    [SerializeField]
    private string[] autoDisableComponentNames =
    {
        "PlayerCamera",
        "PlayerInput",
        "PlayerController",
        "PlayerWeaponInput",
        "PlayerInteraction"
    };

    [Header("Optional: Extra Manual Scripts To Disable")]
    [SerializeField] private Behaviour[] scriptsToDisableOnEnd;

    private GameObject playerObject;
    private PlayerHealth playerHealth;
    private bool isSubscribedToPlayer;
    private bool hasEnded;
    private bool isPanelVisible;

    public bool HasEnded => hasEnded;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (victoryPanel != null) victoryPanel.SetActive(false);
        if (defeatPanel != null) defeatPanel.SetActive(false);

        ConfigureOptionalButtons();
    }

    private void Start()
    {
        TryBindPlayerHealth();
    }

    private void Update()
    {
        if (hasEnded || isSubscribedToPlayer) return;

        // 若 Player 是在開局後才動態生成，待生成後補綁事件
        TryBindPlayerHealth();
    }

    private void LateUpdate()
    {
        if (isPanelVisible && unlockCursorOnEnd)
        {
            if (Cursor.lockState != CursorLockMode.None)
                Cursor.lockState = CursorLockMode.None;
            if (!Cursor.visible)
                Cursor.visible = true;
        }
    }

    private void OnDestroy()
    {
        UnbindPlayerHealth();

        if (Instance == this)
            Instance = null;

        if (Time.timeScale == 0f)
            Time.timeScale = 1f;
    }

    public void TriggerVictory(string customSubtitle = null)
    {
        if (hasEnded) return;
        hasEnded = true;

        if (!string.IsNullOrEmpty(customSubtitle) && victorySubtitleText != null)
            victorySubtitleText.text = customSubtitle;

        StartCoroutine(ShowEndPanelRoutine(victoryPanel, victoryDelay));
    }

    public void TriggerDefeat(string customSubtitle = null)
    {
        if (hasEnded) return;
        hasEnded = true;

        if (!string.IsNullOrEmpty(customSubtitle) && defeatSubtitleText != null)
            defeatSubtitleText.text = customSubtitle;

        StartCoroutine(ShowEndPanelRoutine(defeatPanel, defeatDelay));
    }

    private void HandlePlayerDied()
    {
        TriggerDefeat();
    }

    private IEnumerator ShowEndPanelRoutine(GameObject panel, float delay)
    {
        if (delay > 0f)
            yield return new WaitForSecondsRealtime(delay);

        DisablePlayerControls();

        if (panel != null)
            panel.SetActive(true);

        isPanelVisible = true;

        if (pauseGameOnEnd)
            Time.timeScale = 0f;

        if (unlockCursorOnEnd)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    private void DisablePlayerControls()
    {
        if (scriptsToDisableOnEnd != null)
        {
            foreach (Behaviour script in scriptsToDisableOnEnd)
            {
                if (script != null)
                    script.enabled = false;
            }
        }

        if (!autoDisablePlayerControls || autoDisableComponentNames == null || autoDisableComponentNames.Length == 0)
            return;

        HashSet<string> targetNames = new HashSet<string>(autoDisableComponentNames);

        if (playerObject == null)
            playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            DisableMatchingBehaviours(playerObject.GetComponentsInChildren<Behaviour>(true), targetNames);
        }

        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            DisableMatchingBehaviours(mainCam.GetComponents<Behaviour>(), targetNames);
        }
        else
        {
            foreach (Camera cam in Camera.allCameras)
            {
                if (cam != null)
                    DisableMatchingBehaviours(cam.GetComponents<Behaviour>(), targetNames);
            }
        }
    }

    private void DisableMatchingBehaviours(Behaviour[] behaviours, HashSet<string> targetNames)
    {
        if (behaviours == null) return;

        foreach (Behaviour b in behaviours)
        {
            if (b != null && targetNames.Contains(b.GetType().Name))
                b.enabled = false;
        }
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadNextLevel()
    {
        if (string.IsNullOrEmpty(nextSceneName)) return;
        Time.timeScale = 1f;
        SceneManager.LoadScene(nextSceneName);
    }

    public void LoadMainMenu()
    {
        if (string.IsNullOrEmpty(mainMenuSceneName)) return;
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    private void ConfigureOptionalButtons()
    {
        bool hasNext = !string.IsNullOrEmpty(nextSceneName);
        if (nextLevelButton != null)
            nextLevelButton.gameObject.SetActive(hasNext);

        bool hasMenu = !string.IsNullOrEmpty(mainMenuSceneName);
        if (victoryMainMenuButton != null)
            victoryMainMenuButton.gameObject.SetActive(hasMenu);
        if (defeatMainMenuButton != null)
            defeatMainMenuButton.gameObject.SetActive(hasMenu);
    }

    private void TryBindPlayerHealth()
    {
        playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject == null) return;

        playerHealth = playerObject.GetComponentInParent<PlayerHealth>();
        if (playerHealth == null) return;

        playerHealth.OnDied += HandlePlayerDied;
        isSubscribedToPlayer = true;

        if (playerHealth.IsDead)
            TriggerDefeat();
    }

    private void UnbindPlayerHealth()
    {
        if (isSubscribedToPlayer && playerHealth != null)
            playerHealth.OnDied -= HandlePlayerDied;

        isSubscribedToPlayer = false;
    }
}