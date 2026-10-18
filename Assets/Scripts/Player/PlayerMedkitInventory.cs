using System;
using UnityEngine;

public class PlayerMedkitInventory : MonoBehaviour
{
    [Header("Medkit Settings")]
    [SerializeField, Min(0)] private int startingMedkits = 0;

    [Header("Runtime Status")]
    [SerializeField] private int currentMedkits;

    public int CurrentMedkits => currentMedkits;

    public event Action<int> OnMedkitsChanged;

    private void Awake()
    {
        currentMedkits = Mathf.Max(0, startingMedkits);
    }

    public bool AddMedkit(int amount = 1)
    {
        if (amount <= 0 || currentMedkits > int.MaxValue - amount)
            return false;

        currentMedkits += amount;

        Debug.Log($"Medkit +{amount}. Total: {currentMedkits}");

        OnMedkitsChanged?.Invoke(currentMedkits);
        return true;
    }

    public bool TryUseMedkit()
    {
        if (currentMedkits <= 0)
            return false;

        currentMedkits--;

        Debug.Log($"Medkit used. Remaining: {currentMedkits}");

        OnMedkitsChanged?.Invoke(currentMedkits);
        return true;
    }
}