using System.Collections.Generic;
using UnityEngine;

public class PuzzleDoor : MonoBehaviour
{
    [Header("Door Settings")]
    [SerializeField] private Transform door;
    [SerializeField] private Vector3 openOffset = new Vector3(0f, 4f, 0f);
    [SerializeField] private float openSpeed = 2f;

    private readonly Dictionary<PuzzleSwitch, bool> switchStates = new();

    private Vector3 closedPosition;
    private Vector3 openPosition;
    private AudioSource doorSound;

    private bool isOpen;
    private bool isOpening;

    private void Start()
    {
        if (door == null)
            door = transform;

        closedPosition = door.position;
        openPosition = closedPosition + openOffset;

        doorSound = GetComponent<AudioSource>();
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

    public void OpenDoor()
    {
        if (isOpen)
            return;

        isOpen = true;
        isOpening = true;

        doorSound.Play();
    }
}