using TMPro;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class Level3CompositionManager : MonoBehaviour
{
    public static Level3CompositionManager Instance { get; private set; }

    [Header("Input")]
    [SerializeField] private KeyCode interactKey = KeyCode.E;

    [Header("UI (Optional)")]
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private TMP_Text promptText;

    public bool HasDataChip { get; private set; }
    public bool HasPowerCell { get; private set; }
    public bool IsComposedOnBench { get; private set; }
    public bool HasOverrideCore { get; private set; }
    public bool IsOverrideUsed { get; private set; }

    public KeyCode InteractKey => interactKey;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        RefreshStatusUI();
        ClearPrompt();
    }

    public bool IsInteractPressed()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current == null) return false;
        if (interactKey == KeyCode.F) return Keyboard.current.fKey.wasPressedThisFrame;
        return Keyboard.current.eKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(interactKey);
#endif
    }

    public void CollectDataChip()
    {
        HasDataChip = true;
        RefreshStatusUI();
    }

    public void CollectPowerCell()
    {
        HasPowerCell = true;
        RefreshStatusUI();
    }

    public bool CanCompose()
    {
        return HasDataChip && HasPowerCell && !IsComposedOnBench && !HasOverrideCore && !IsOverrideUsed;
    }

    public bool ComposeOverrideCore()
    {
        if (!CanCompose()) return false;

        HasDataChip = false;
        HasPowerCell = false;
        IsComposedOnBench = true;
        RefreshStatusUI();
        return true;
    }

    public bool TakeComposedCore()
    {
        if (!IsComposedOnBench) return false;

        IsComposedOnBench = false;
        HasOverrideCore = true;
        RefreshStatusUI();
        return true;
    }

    public bool ConsumeOverrideCore()
    {
        if (!HasOverrideCore) return false;

        HasOverrideCore = false;
        IsOverrideUsed = true;
        RefreshStatusUI();
        return true;
    }

    public void SetPrompt(string message)
    {
        if (promptText == null) return;
        promptText.text = message;
        promptText.gameObject.SetActive(!string.IsNullOrEmpty(message));
    }

    public void ClearPrompt()
    {
        SetPrompt(string.Empty);
    }

    private void RefreshStatusUI()
    {
        if (statusText == null) return;

        if (IsOverrideUsed)
        {
            statusText.text = "OMEGA Override Core: ACTIVATED";
        }
        else if (HasOverrideCore)
        {
            statusText.text = "Inventory: [OMEGA Override Core]";
        }
        else if (IsComposedOnBench)
        {
            statusText.text = "Assembly Station: OMEGA Override Core Ready";
        }
        else
        {
            int chip = HasDataChip ? 1 : 0;
            int cell = HasPowerCell ? 1 : 0;
            statusText.text = $"Components: Data Chip ({chip}/1) | Power Cell ({cell}/1)";
        }
    }
}