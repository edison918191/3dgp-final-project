using UnityEngine;

public class KeyDoor : MonoBehaviour, IInteractable
{
    [Header("Puzzle Setup")]
    [Tooltip("Unique ID matching the KeyItem required to unlock this door.")]
    [SerializeField] private ItemData keyData;
    [SerializeField] private PuzzleDoor puzzleDoor;

    [Tooltip("Whether the key should be consumed from inventory upon opening.")]
    [SerializeField] private bool consumeKeyOnUse = true;

    // Internal State
    private bool isUnlocked = false;

    private void Start()
    {
        // Ensure trigger collider exists on interaction zone
        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            col.isTrigger = true;
        }
    }

    public void Interact(GameObject playerObj)
    {
        TryUnlockDoor(playerObj);
    }

    public void TryUnlockDoor(GameObject playerObj)
    {
        if (isUnlocked) return;

        PlayerInventory inventory = playerObj.GetComponent<PlayerInventory>();

        if (inventory != null && inventory.HasItem(keyData))
        {
            UnlockDoor(inventory);
        }
    }

    private void UnlockDoor(PlayerInventory inventory)
    {
        isUnlocked = true;

        if (consumeKeyOnUse && inventory != null)
        {
            inventory.ConsumeItem(keyData);
        }

        puzzleDoor.OpenDoor();
    }
}