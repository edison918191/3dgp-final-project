using UnityEngine;

/// <summary>Interactable console used by Level3TimedSyncPuzzle.</summary>
public sealed class Level3TimedSyncConsole : MonoBehaviour, IInteractable
{
    public enum VisualState { Ready, Active, Solved }

    private Level3TimedSyncPuzzle puzzle;
    private bool isFirst;
    private Renderer[] displayRenderers;

    public void Initialize(Level3TimedSyncPuzzle owner, bool first, GameObject display)
    {
        puzzle = owner;
        isFirst = first;
        displayRenderers = display != null
            ? display.GetComponentsInChildren<Renderer>(true)
            : System.Array.Empty<Renderer>();

        if (display == null)
            Debug.LogWarning("Could not find the security switch display for " + name + ".", this);

        SetVisual(VisualState.Ready);
    }

    public void Interact(GameObject interactor)
    {
        if (puzzle != null)
            puzzle.Activate(isFirst);
    }

    public void SetVisual(VisualState state)
    {
        if (displayRenderers == null)
            return;

        Color color = state == VisualState.Solved
            ? new Color(0.01f, 0.55f, 0.08f)
            : state == VisualState.Active
                ? new Color(1f, 0.68f, 0.12f)
                : new Color(0.15f, 0.55f, 0.9f);

        float emissionIntensity = state == VisualState.Solved
            ? 0.65f
            : state == VisualState.Ready
                ? 0.9f
                : 1.1f;
        Color emissionColor = color * emissionIntensity;

        MaterialPropertyBlock block = new MaterialPropertyBlock();
        foreach (Renderer item in displayRenderers)
        {
            item.GetPropertyBlock(block);
            block.SetColor("_BaseColor", color);
            block.SetColor("_Color", color);
            block.SetColor("_EmissionColor", emissionColor);
            item.SetPropertyBlock(block);
        }
    }
}
