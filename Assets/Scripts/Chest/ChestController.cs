using UnityEngine;

public class ChestController : MonoBehaviour, IInteractable
{
    public enum ChestState
    {
        Closed,
        Opened
    }

    [Header("Chest State")]
    [SerializeField] private ChestState currentState = ChestState.Closed;

    [Header("Chest Reward")]
    [SerializeField] private ChestRewardData reward;

    public bool IsOpened => currentState == ChestState.Opened;

    public void SetReward(ChestRewardData newReward)
    {
        if (IsOpened)
            return;

        reward = newReward;
    }

    public void Interact(GameObject interactor)
    {
        if (IsOpened)
            return;

        OpenChest(interactor);
    }

    private void OpenChest(GameObject interactor)
    {
        if (reward == null)
        {
            Debug.LogWarning(
                $"{gameObject.name}: Chest reward is not assigned!"
            );
            return;
        }

        currentState = ChestState.Opened;

        Debug.Log($"{gameObject.name}: Chest opened!");

        // 發放獎勵
        reward.GiveReward(interactor);

        // 寶箱消失
        Destroy(gameObject);
    }
}