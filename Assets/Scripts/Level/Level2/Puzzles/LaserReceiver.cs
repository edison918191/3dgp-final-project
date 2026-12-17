using UnityEngine;

public class LaserReceiver : MonoBehaviour
{
    [Header("Grid Settings")]
    [SerializeField] private Vector2Int gridPosition;

    [Header("Visual Settings")]
    [SerializeField] private GameObject activeVisual;
    [SerializeField] private GameObject inactiveVisual;

    public Vector2Int GridPosition => gridPosition;
    private AudioSource activationSound;

    private void Start()
    {
        activationSound = GetComponent<AudioSource>();
        SetActive(false);
    }

    public void SetActive(bool active)
    {
        if (activeVisual != null) 
            activeVisual.SetActive(active);

        if (inactiveVisual != null)
            inactiveVisual.SetActive(!active);

        if (active)
        {
            activationSound.Play();
        }
    }
}