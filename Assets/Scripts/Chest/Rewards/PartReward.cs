using UnityEngine;

[CreateAssetMenu(
    fileName = "PartReward",
    menuName = "Chest/Rewards/Part Reward"
)]
public class PartReward : ChestRewardData
{
    [SerializeField] private int amount = 1;

    public override void GiveReward(GameObject player)
    {
        LevelManager levelManager =
            Object.FindAnyObjectByType<LevelManager>();

        if (levelManager == null)
        {
            Debug.LogWarning("LevelManager not found!");
            return;
        }

        levelManager.AddPart(amount);

        Debug.Log($"Chest Reward: +{amount} Part");
    }
}