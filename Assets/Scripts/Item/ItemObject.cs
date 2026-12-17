using UnityEngine;

public class ItemObject : MonoBehaviour
{
    [Header("Item Properties")]
    [SerializeField] private ItemData itemData;

    [Header("Visual Motion")]
    [SerializeField] private float rotationSpeed = 45f;
    [SerializeField] private float bobbingSpeed = 2f;
    [SerializeField] private float bobbingHeight = 0.2f;

    [Header("Audio & Effects")]
    [SerializeField] private AudioClip pickupSound;
    [SerializeField] private GameObject pickupVFX;

    public ItemData ItemData => itemData;

    private Vector3 startPos;

    private void Start()
    {
        startPos = transform.position;
    }

    private void Update()
    {
        // Continuous gentle rotation & vertical bobbing motion
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);
        float newY = startPos.y + Mathf.Sin(Time.time * bobbingSpeed) * bobbingHeight;
        transform.position = new Vector3(startPos.x, newY, startPos.z);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Grant key to Player Inventory
            PlayerInventory inventory = other.GetComponent<PlayerInventory>();
            if (inventory == null)
            {
                inventory = other.gameObject.AddComponent<PlayerInventory>();
            }

            inventory.AddItem(itemData);

            if (pickupSound != null)
            {
                AudioSource.PlayClipAtPoint(pickupSound, transform.position);
            }

            if (pickupVFX != null)
            {
                Instantiate(pickupVFX, transform.position, Quaternion.identity);
            }

            Destroy(gameObject);
        }
    }
}