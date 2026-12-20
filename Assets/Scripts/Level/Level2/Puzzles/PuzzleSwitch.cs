using UnityEngine;

public class PuzzleSwitch : MonoBehaviour, IInteractable
{
    [Header("Switch Settings")]
    [SerializeField] private bool isOn;

    [Header("Visual Settings")]
    [SerializeField] private GameObject onVisual;
    [SerializeField] private GameObject offVisual;
    [SerializeField] private ParticleSystem sparkParticle;
    [SerializeField] private AudioSource sparkSound;

    private AudioSource switchSound;
    private PuzzleSwitchDoor puzzleDoor;

    private void Start()
    {
        UpdateVisual();
        switchSound = GetComponent<AudioSource>();
    }

    public void Initialize(PuzzleSwitchDoor door)
    {
        puzzleDoor = door;

        // Register the initial state.
        puzzleDoor.UpdateSwitchState(this, isOn);
    }

    public void Toggle()
    {
        isOn = !isOn;

        UpdateVisual();
        switchSound.Play();

        if (isOn)
        {
            sparkParticle.Play();
            sparkSound.Play();
        }

        if (puzzleDoor != null)
        {
            puzzleDoor.UpdateSwitchState(this, isOn);
        }
    }

    private void UpdateVisual()
    {
        if (onVisual != null)
            onVisual.SetActive(isOn);

        if (offVisual != null)
            offVisual.SetActive(!isOn);
    }

    public bool IsOn()
    {
        return isOn;
    }

    public void Interact(GameObject interactor)
    {
        Toggle();
    }
}