using UnityEngine;

/// <summary>Interactable side terminal or the central puzzle start table.</summary>
public sealed class Level3SequenceConsole : MonoBehaviour, IInteractable
{
    public enum VisualState { Ready, Active, Solved, Wrong }

    private Level3SequencePuzzle puzzle;
    private Renderer[] displayRenderers;
    private int sequenceIndex;
    private bool isCentral;

    public void Initialize(Level3SequencePuzzle owner, int index, bool central, GameObject display)
    {
        puzzle = owner;
        sequenceIndex = index;
        isCentral = central;
        displayRenderers = display != null
            ? display.GetComponentsInChildren<Renderer>(true)
            : System.Array.Empty<Renderer>();
        SetVisual(VisualState.Ready);
    }

    public void Interact(GameObject interactor)
    {
        if (puzzle == null)
            return;

        if (isCentral)
            puzzle.InteractWithCentralTable();
        else
            puzzle.SelectConsole(sequenceIndex);
    }

    public void SetVisual(VisualState state)
    {
        if (displayRenderers == null || displayRenderers.Length == 0)
            return;

        Color color = state == VisualState.Active
            ? new Color(1f, 0.7f, 0.12f)
            : state == VisualState.Solved
                ? new Color(0.01f, 0.55f, 0.08f)
                : state == VisualState.Wrong
                    ? new Color(1f, 0.12f, 0.12f)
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
