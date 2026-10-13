using UnityEngine;

public class BossGate : MonoBehaviour, IInteractable
{
    public enum GateState
    {
        Locked,
        Unlocked
    }

    [Header("Gate Settings")]
    [SerializeField] private LevelManager levelManager;

    [Header("Gate State")]
    [SerializeField] private GateState currentState = GateState.Locked;

    [Header("Gate Object")]
    [SerializeField] private GameObject gateObject;

    public bool IsUnlocked => currentState == GateState.Unlocked;

    public void Interact(GameObject interactor)
    {
        if (IsUnlocked)
        {
            Debug.Log("Boss Gate is already unlocked.");
            return;
        }

        if (levelManager == null)
        {
            Debug.LogWarning("BossGate: LevelManager is not assigned!");
            return;
        }

        if (!levelManager.IsPartObjectiveCompleted)
        {
            Debug.Log(
                $"Boss Gate Locked! Parts: " +
                $"{levelManager.CollectedParts}/{levelManager.RequiredParts}"
            );

            return;
        }

        UnlockGate();
    }

    private void UnlockGate()
    {
        currentState = GateState.Unlocked;

        Debug.Log("Boss Gate Unlocked!");

        if (gateObject != null)
        {
            gateObject.SetActive(false);
        }

        // TODO: Play gate opening animation
        // TODO: Play unlocking sound
        // TODO: Trigger boss battle
    }
}