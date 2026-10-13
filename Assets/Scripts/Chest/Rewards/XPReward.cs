using UnityEngine;

[CreateAssetMenu(
    fileName = "XPReward",
    menuName = "Chest/Rewards/XP Reward"
)]
public class XPReward : ChestRewardData
{
    [SerializeField] private int amount = 50;

    public override void GiveReward(GameObject player)
    {
        PlayerExperience experience =
            player.GetComponentInParent<PlayerExperience>();

        if (experience == null)
        {
            Debug.LogWarning("PlayerExperience not found!");
            return;
        }

        experience.AddXP(amount);

        Debug.Log($"Chest Reward: +{amount} XP");
    }
}
