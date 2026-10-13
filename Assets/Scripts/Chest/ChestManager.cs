using System.Collections.Generic;
using UnityEngine;

public class ChestManager : MonoBehaviour
{
    [Header("Chest Settings")]
    [SerializeField] private ChestController[] chests;

    [Header("Part Reward")]
    [SerializeField] private ChestRewardData partReward;
    [SerializeField] private int requiredParts = 3;

    [Header("Normal Rewards")]
    [SerializeField] private ChestRewardData[] normalRewards;

    private void Start()
    {
        AssignRewards();
    }

    private void AssignRewards()
    {
        if (chests == null || chests.Length < requiredParts)
        {
            Debug.LogError(
                "ChestManager: Not enough chests for required parts!"
            );
            return;
        }

        if (partReward == null ||
            normalRewards == null ||
            normalRewards.Length == 0)
        {
            Debug.LogError(
                "ChestManager: Reward settings are incomplete!"
            );
            return;
        }

        List<ChestController> shuffledChests =
            new List<ChestController>(chests);

        // Fisher-Yates Shuffle
        for (int i = shuffledChests.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);

            ChestController temp = shuffledChests[i];
            shuffledChests[i] = shuffledChests[randomIndex];
            shuffledChests[randomIndex] = temp;
        }

        for (int i = 0; i < shuffledChests.Count; i++)
        {
            ChestController chest = shuffledChests[i];

            if (i < requiredParts)
            {
                chest.SetReward(partReward);
            }
            else
            {
                int randomIndex =
                    Random.Range(0, normalRewards.Length);

                chest.SetReward(normalRewards[randomIndex]);
            }
        }

        Debug.Log(
            $"ChestManager: Assigned rewards to {chests.Length} chests. " +
            $"Total parts: {requiredParts}"
        );
    }
}