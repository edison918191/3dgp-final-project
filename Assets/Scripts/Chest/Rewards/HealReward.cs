using UnityEngine;

[CreateAssetMenu(
    fileName = "HealReward",
    menuName = "Chest/Rewards/Heal Reward"
)]
public class HealReward : ChestRewardData
{
    [SerializeField] private float amount = 50f;

    public override void GiveReward(GameObject player)
    {
        PlayerHealth health =
            player.GetComponentInParent<PlayerHealth>();

        if (health == null)
        {
            Debug.LogWarning("PlayerHealth not found!");
            return;
        }

        health.Heal(amount);

        Debug.Log($"Chest Reward: +{amount} HP");
    }
}