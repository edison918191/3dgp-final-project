using System.Collections.Generic;
using UnityEngine;

public class PuzzleSwitchDoor : MonoBehaviour
{
    [Header("Puzzle Settings")]
    [SerializeField] private PuzzleSwitch[] switches;
    [SerializeField] private int requiredSwitches = 3;

    [Header("Door Settings")]
    [SerializeField] private Transform door;
    [SerializeField] private Vector3 openOffset = new Vector3(0f, 4f, 0f);
    [SerializeField] private float openSpeed = 2f;

    private readonly Dictionary<PuzzleSwitch, bool> switchStates = new();

    private Vector3 closedPosition;
    private Vector3 openPosition;

    private bool isOpen;
    private bool isOpening;
    private AudioSource doorSound;

    private void Start()
    {
        doorSound = GetComponent<AudioSource>();

        if (door == null)
            door = transform;

        closedPosition = door.position;
        openPosition = closedPosition + openOffset;

        foreach (PuzzleSwitch puzzleSwitch in switches)
        {
            if (puzzleSwitch == null)
                continue;

            puzzleSwitch.Initialize(this);
        }

        CheckPuzzle();
    }

    private void Update()
    {
        if (!isOpening)
            return;

        door.position = Vector3.MoveTowards(
            door.position,
            openPosition,
            openSpeed * Time.deltaTime
        );

        if (Vector3.Distance(door.position, openPosition) < 0.01f)
        {
            door.position = openPosition;
            isOpening = false;
        }
    }

    public void UpdateSwitchState(PuzzleSwitch puzzleSwitch, bool state)
    {
        switchStates[puzzleSwitch] = state;

        CheckPuzzle();
    }

    private void CheckPuzzle()
    {
        int activeSwitches = 0;

        foreach (bool state in switchStates.Values)
        {
            if (state)
                activeSwitches++;
        }

        if (activeSwitches >= requiredSwitches)
        {
            OpenDoor();
        }
    }

    private void OpenDoor()
    {
        if (isOpen)
            return;

        isOpen = true;
        isOpening = true;

        doorSound.Play();
    }
}