using UnityEngine;

/// <summary>Timed two-console puzzle for Level 3. West console must be activated first.</summary>
public sealed class Level3TimedSyncPuzzle : MonoBehaviour
{
    [SerializeField] private float syncWindowSeconds = 15f;
    [SerializeField] private string firstConsoleName = "Security switch console -1";
    [SerializeField] private string secondConsoleName = "Security switch console 1";
    [SerializeField] private string firstDisplayName = "Security switch display -1";
    [SerializeField] private string secondDisplayName = "Security switch display 1";
    [SerializeField] private string barrierName = "Energy Barrier 0";
    [SerializeField] private EnemySpawner spawnerToStartAfterBarrier;

    private const string DefaultPrompt = "Power Sync: Activate the left security console to start.";
    private static string sharedPrompt = DefaultPrompt;
    private static float sharedPromptDeadline;
    private static bool sharedPromptHasCountdown;
    private static string contextualPrompt;

    private Level3TimedSyncConsole firstConsole;
    private Level3TimedSyncConsole secondConsole;
    private GameObject barrier;
    private float deadline;
    private bool waitingForSecond;
    private bool completed;

    public static void ResetPromptState()
    {
        sharedPrompt = DefaultPrompt;
        sharedPromptDeadline = 0f;
        sharedPromptHasCountdown = false;
        contextualPrompt = null;
    }

    public static void ShowPrompt(string text)
    {
        sharedPrompt = text;
        sharedPromptHasCountdown = false;
        contextualPrompt = null;
    }

    public static void SetContextPrompt(string text)
    {
        contextualPrompt = text;
    }

    public static void ClearContextPrompt()
    {
        contextualPrompt = null;
    }

    private static void ShowTimedPrompt(string text, float endTime)
    {
        contextualPrompt = null;
        sharedPrompt = text;
        sharedPromptDeadline = endTime;
        sharedPromptHasCountdown = true;
    }

    private void Awake()
    {
        ResetPromptState();
        GameObject firstObject = GameObject.Find(firstConsoleName);
        GameObject secondObject = GameObject.Find(secondConsoleName);
        GameObject firstDisplay = GameObject.Find(firstDisplayName);
        GameObject secondDisplay = GameObject.Find(secondDisplayName);
        barrier = GameObject.Find(barrierName);

        if (firstObject != null && secondObject != null)
        {
            firstConsole = ConfigureConsole(firstObject, firstDisplay, true);
            secondConsole = ConfigureConsole(secondObject, secondDisplay, false);
        }
        else
        {
            Debug.LogError("Level 3 sync puzzle could not find both security consoles.", this);
            enabled = false;
        }

        if (barrier == null)
            Debug.LogError("Level 3 sync puzzle could not find Energy Barrier 0.", this);
    }

    private Level3TimedSyncConsole ConfigureConsole(GameObject target, GameObject display, bool isFirst)
    {
        Level3TimedSyncConsole console = target.GetComponent<Level3TimedSyncConsole>();
        if (console == null)
            console = target.AddComponent<Level3TimedSyncConsole>();
        console.Initialize(this, isFirst, display);

        SphereCollider trigger = target.GetComponent<SphereCollider>();
        if (trigger == null)
            trigger = target.AddComponent<SphereCollider>();
        trigger.radius = 1.15f;
        trigger.isTrigger = true;
        return console;
    }

    public void Activate(bool isFirst)
    {
        if (completed)
        {
            ShowPrompt("Energy Barrier is disabled.");
            return;
        }

        if (!waitingForSecond)
        {
            if (!isFirst)
            {
                ShowPrompt("Wrong order. Activate the left security console first.");
                return;
            }

            waitingForSecond = true;
            deadline = Time.time + syncWindowSeconds;
            firstConsole.SetVisual(Level3TimedSyncConsole.VisualState.Active);
            secondConsole.SetVisual(Level3TimedSyncConsole.VisualState.Ready);
            ShowTimedPrompt("Left console online! Reach the right console.", deadline);
            return;
        }

        if (isFirst)
        {
            ResetPuzzle("Sync reset. Activate the left security console first.");
            return;
        }

        completed = true;
        waitingForSecond = false;
        firstConsole.SetVisual(Level3TimedSyncConsole.VisualState.Solved);
        secondConsole.SetVisual(Level3TimedSyncConsole.VisualState.Solved);
        if (barrier != null)
            barrier.SetActive(false);
        if (spawnerToStartAfterBarrier != null)
            spawnerToStartAfterBarrier.StartSpawning();
        ShowPrompt("Sync complete! Energy Barrier is disabled.");
    }

    private void Update()
    {
        if (waitingForSecond && Time.time >= deadline)
            ResetPuzzle("Sync timed out. Restart at the left console.");
    }

    private void ResetPuzzle(string newMessage)
    {
        waitingForSecond = false;
        firstConsole.SetVisual(Level3TimedSyncConsole.VisualState.Ready);
        secondConsole.SetVisual(Level3TimedSyncConsole.VisualState.Ready);
        ShowPrompt(newMessage);
    }

    private void OnGUI()
    {
        string displayText = !string.IsNullOrEmpty(contextualPrompt)
            ? contextualPrompt
            : sharedPromptHasCountdown
                ? sharedPrompt + "  " + Mathf.Max(0f, sharedPromptDeadline - Time.time).ToString("0.0") + " s"
                : sharedPrompt;

        GUIStyle style = new GUIStyle(GUI.skin.box)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 24,
            fontStyle = FontStyle.Bold,
            wordWrap = true,
            padding = new RectOffset(14, 14, 10, 10)
        };
        style.normal.textColor = Color.white;
        float width = Mathf.Min(960f, Screen.width - 40f);
        const float height = 76f;
        GUI.Box(new Rect((Screen.width - width) * 0.5f, Screen.height - 235f, width, height), displayText, style);
    }
}
