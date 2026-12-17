using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    private Dictionary<ItemData, int> collectedItems = new();
    private ItemNotificationUI notificationUI;

    private void Start()
    {
        notificationUI = FindAnyObjectByType<ItemNotificationUI>();
    }

    public void AddItem(ItemData item, int amount = 1)
    {
        if (item == null || amount <= 0)
            return;

        if (!collectedItems.ContainsKey(item))
        {
            collectedItems[item] = 0;
        }

        collectedItems[item] += amount;
        notificationUI.ShowNotification(item.ItemName, true, amount);

        // Automatically check whether a recipe can be crafted.
        if (ItemCrafter.Instance != null)
        {
            ItemCrafter.Instance.TryCraftAll(this);
        }
    }

    public bool HasItem(ItemData item, int amount = 1)
    {
        return collectedItems.TryGetValue(item, out int count)
            && count >= amount;
    }

    public int GetItemCount(ItemData item)
    {
        if (collectedItems.TryGetValue(item, out int count))
            return count;

        return 0;
    }

    public bool ConsumeItem(ItemData item, int amount = 1)
    {
        if (!HasItem(item, amount))
            return false;

        collectedItems[item] -= amount;
        notificationUI.ShowNotification(item.ItemName, false, amount);

        if (collectedItems[item] <= 0)
        {
            collectedItems.Remove(item);
        }

        return true;
    }
}