using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Sequence memory puzzle started at the Central Operations Table.</summary>
public sealed class Level3SequencePuzzle : MonoBehaviour
{
    [SerializeField] private int sequenceLength = 4;
    [SerializeField] private float highlightDuration = 0.65f;
    [SerializeField] private float pauseBetweenHighlights = 0.25f;
    [SerializeField] private float wrongAnswerPause = 0.8f;
    [SerializeField] private float startPromptRange = 7f;

    private readonly List<Level3SequenceConsole> consoles = new List<Level3SequenceConsole>();
    private readonly List<int> sequence = new List<int>();
    private GameObject barrier;
    private Transform centralTable;
    private Transform playerTransform;
    private PuzzleState state = PuzzleState.WaitingToStart;
    private int inputIndex;
    private bool startContextVisible;

    private enum PuzzleState { WaitingToStart, ShowingSequence, AwaitingInput, WrongAnswerFeedback, Solved }

    // Consoles behind Energy Barrier 1 are excluded from the puzzle.
    private static readonly string[] ConsoleNames =
    {
        "West tactical console -25", "West tactical console -12", "West tactical console 1",
        "East tactical console -25", "East tactical console -12", "East tactical console 1"
    };

    private static readonly string[] DisplayNames =
    {
        "West console display -25", "West console display -12", "West console display 1",
        "East console display -25", "East console display -12", "East console display 1"
    };

    private void Awake()
    {
        barrier = GameObject.Find("Energy Barrier 1");
        GameObject table = GameObject.Find("Central operations table");
        if (table == null)
        {
            Debug.LogError("Puzzle 1 could not find Central operations table.", this);
            enabled = false;
            return;
        }

        centralTable = table.transform;
        PlayerInteraction playerInteraction = FindAnyObjectByType<PlayerInteraction>();
        if (playerInteraction != null)
            playerTransform = playerInteraction.transform;

        ConfigureConsole(table, null, -1, true);
        for (int i = 0; i < ConsoleNames.Length; i++)
        {
            GameObject consoleObject = GameObject.Find(ConsoleNames[i]);
            GameObject displayObject = GameObject.Find(DisplayNames[i]);
            if (consoleObject == null || displayObject == null)
            {
                Debug.LogWarning("Puzzle 1 could not find console/display pair: " + ConsoleNames[i], this);
                continue;
            }

            consoles.Add(ConfigureConsole(consoleObject, displayObject, consoles.Count, false));
        }

        if (consoles.Count < sequenceLength)
        {
            Debug.LogError("Puzzle 1 needs at least " + sequenceLength + " accessible consoles.", this);
            enabled = false;
            return;
        }

        Level3TimedSyncPuzzle.ClearContextPrompt();
    }

    private void Update()
    {
        if (state != PuzzleState.WaitingToStart || centralTable == null || playerTransform == null)
            return;

        bool nearby = (playerTransform.position - centralTable.position).sqrMagnitude <= startPromptRange * startPromptRange;
        if (nearby == startContextVisible)
            return;

        startContextVisible = nearby;
        if (nearby)
            Level3TimedSyncPuzzle.SetContextPrompt("Use E at the Central Operations Table to begin sequence puzzle.");
        else
            Level3TimedSyncPuzzle.ClearContextPrompt();
    }

    private Level3SequenceConsole ConfigureConsole(GameObject target, GameObject display, int index, bool isCentral)
    {
        Level3SequenceConsole console = target.GetComponent<Level3SequenceConsole>();
        if (console == null)
            console = target.AddComponent<Level3SequenceConsole>();
        console.Initialize(this, index, isCentral, display);

        SphereCollider trigger = target.GetComponent<SphereCollider>();
        if (trigger == null)
            trigger = target.AddComponent<SphereCollider>();
        trigger.radius = isCentral ? 0.28f : 0.4f;
        trigger.isTrigger = true;
        return console;
    }

    public void InteractWithCentralTable()
    {
        startContextVisible = false;
        Level3TimedSyncPuzzle.ClearContextPrompt();

        if (state == PuzzleState.Solved)
        {
            Level3TimedSyncPuzzle.ShowPrompt("Sequence puzzle complete. Energy Barrier is disabled.");
            return;
        }

        if (state == PuzzleState.ShowingSequence || state == PuzzleState.AwaitingInput || state == PuzzleState.WrongAnswerFeedback)
            return;

        BuildSequence();
        inputIndex = 0;
        state = PuzzleState.ShowingSequence;
        Level3TimedSyncPuzzle.ShowPrompt("Memorize the highlighted console sequence.");
        StartCoroutine(ShowSequence());
    }

    public void SelectConsole(int index)
    {
        if (state != PuzzleState.AwaitingInput || index < 0 || index >= consoles.Count)
            return;

        if (sequence[inputIndex] != index)
        {
            state = PuzzleState.WrongAnswerFeedback;
            StartCoroutine(ShowWrongAnswer(index));
            return;
        }

        consoles[index].SetVisual(Level3SequenceConsole.VisualState.Solved);
        inputIndex++;
        if (inputIndex >= sequence.Count)
        {
            state = PuzzleState.Solved;
            if (barrier != null)
                barrier.SetActive(false);
            Level3TimedSyncPuzzle.ShowPrompt("Sequence correct! Energy Barrier is disabled.");
            return;
        }

        Level3TimedSyncPuzzle.ShowPrompt("Correct: " + inputIndex + "/" + sequence.Count + ". Continue the sequence.");
    }

    private void BuildSequence()
    {
        sequence.Clear();
        List<int> available = new List<int>();
        for (int i = 0; i < consoles.Count; i++)
            available.Add(i);

        for (int i = 0; i < sequenceLength; i++)
        {
            int selected = Random.Range(0, available.Count);
            sequence.Add(available[selected]);
            available.RemoveAt(selected);
        }

        foreach (Level3SequenceConsole console in consoles)
            console.SetVisual(Level3SequenceConsole.VisualState.Ready);
    }

    private IEnumerator ShowSequence()
    {
        yield return new WaitForSeconds(0.45f);
        for (int i = 0; i < sequence.Count; i++)
        {
            consoles[sequence[i]].SetVisual(Level3SequenceConsole.VisualState.Active);
            yield return new WaitForSeconds(highlightDuration);
            consoles[sequence[i]].SetVisual(Level3SequenceConsole.VisualState.Ready);
            yield return new WaitForSeconds(pauseBetweenHighlights);
        }

        inputIndex = 0;
        state = PuzzleState.AwaitingInput;
        Level3TimedSyncPuzzle.ShowPrompt("Sequence shown. Repeat it by interacting with the consoles.");
    }

    private IEnumerator ShowWrongAnswer(int wrongIndex)
    {
        consoles[wrongIndex].SetVisual(Level3SequenceConsole.VisualState.Wrong);
        Level3TimedSyncPuzzle.ShowPrompt("Incorrect sequence. Return to the Central Operations Table and try again.");
        yield return new WaitForSeconds(wrongAnswerPause);
        foreach (Level3SequenceConsole console in consoles)
            console.SetVisual(Level3SequenceConsole.VisualState.Ready);
        state = PuzzleState.WaitingToStart;
    }
}
