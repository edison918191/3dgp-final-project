using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Level3ComponentPickup : MonoBehaviour
{
    public enum ComponentType
    {
        DataChip,
        PowerCell
    }

    [Header("Settings")]
    [SerializeField] private ComponentType componentType;
    [SerializeField] private bool autoPickupOnTouch = false;
    [SerializeField] private AudioClip pickupSfx;
    [SerializeField, Range(0f, 1f)] private float sfxVolume = 0.8f;

    [Header("Idle Visual")]
    [SerializeField] private float rotateSpeed = 60f;
    [SerializeField] private float bobAmplitude = 0.08f;
    [SerializeField] private float bobSpeed = 2.5f;

    private Vector3 startPos;
    private bool playerInRange;

    private void Start()
    {
        startPos = transform.position;
        GetComponent<Collider>().isTrigger = true;
    }

    private void Update()
    {
        transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime, Space.World);
        float yOffset = Mathf.Sin(Time.time * bobSpeed) * bobAmplitude;
        transform.position = startPos + Vector3.up * yOffset;

        if (!playerInRange || autoPickupOnTouch) return;

        var mgr = Level3CompositionManager.Instance;
        if (mgr != null && mgr.IsInteractPressed())
        {
            Pickup();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!IsPlayer(other)) return;

        playerInRange = true;
        if (autoPickupOnTouch)
        {
            Pickup();
            return;
        }

        var mgr = Level3CompositionManager.Instance;
        if (mgr != null)
        {
            string itemName = componentType == ComponentType.DataChip ? "Data Chip" : "Power Cell";
            mgr.SetPrompt($"[{mgr.InteractKey}] Pick up {itemName}");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!IsPlayer(other)) return;
        playerInRange = false;
        Level3CompositionManager.Instance?.ClearPrompt();
    }

    private void Pickup()
    {
        var mgr = Level3CompositionManager.Instance;
        if (mgr == null) return;

        if (componentType == ComponentType.DataChip)
            mgr.CollectDataChip();
        else
            mgr.CollectPowerCell();

        if (pickupSfx != null)
            AudioSource.PlayClipAtPoint(pickupSfx, transform.position, sfxVolume);

        mgr.ClearPrompt();
        Destroy(gameObject);
    }

    private bool IsPlayer(Collider other)
    {
        return other.CompareTag("Player") || other.transform.root.CompareTag("Player");
    }
}