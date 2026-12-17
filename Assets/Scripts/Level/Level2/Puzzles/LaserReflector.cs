using UnityEngine;

public class LaserReflector : MonoBehaviour, IInteractable
{
    public enum ReflectorOrientation
    {
        Slash,
        Backslash
    }

    [Header("Grid Settings")]
    [SerializeField] private Vector2Int gridPosition;

    [Header("Reflector Settings")]
    [SerializeField] private ReflectorOrientation orientation;

    [Header("Visual Settings")]
    [SerializeField] private Transform visualRoot;

    private LaserManager puzzleManager;
    private AudioSource rotateSound;

    public Vector2Int GridPosition => gridPosition;

    private void Start()
    {
        rotateSound = GetComponent<AudioSource>();
        UpdateVisual();
    }

    public void Initialize(LaserManager manager)
    {
        puzzleManager = manager;
    }

    public void Rotate()
    {
        orientation = orientation == ReflectorOrientation.Slash
            ? ReflectorOrientation.Backslash
            : ReflectorOrientation.Slash;

        rotateSound.Play();

        UpdateVisual();

        if (puzzleManager != null)
        {
            puzzleManager.RefreshLaser();
        }
    }

    public Vector2Int Reflect(Vector2Int incomingDirection)
    {
        if (orientation == ReflectorOrientation.Slash)
        {
            return new Vector2Int(
                incomingDirection.y,
                incomingDirection.x
            );
        }

        return new Vector2Int(
            -incomingDirection.y,
            -incomingDirection.x
        );
    }

    private void UpdateVisual()
    {
        if (visualRoot == null)
            return;

        float rotationY =
            orientation == ReflectorOrientation.Slash ? 45f : -45f;

        visualRoot.localRotation = Quaternion.Euler(0f, rotationY, 0f);
    }

    public void Interact(GameObject interactor)
    {
        Rotate();
    }
}