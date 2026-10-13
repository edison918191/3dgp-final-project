using UnityEngine;

public abstract class ChestRewardData : ScriptableObject
{
    [Header("Reward Info")]
    [SerializeField] private string rewardName;

    public string RewardName => rewardName;

    public abstract void GiveReward(GameObject player);
}