using UnityEngine;

[CreateAssetMenu(
    fileName = "CoinReward",
    menuName = "Chest/Rewards/Coin Reward"
)]
public class CoinReward : ChestRewardData
{
    [SerializeField] private int amount = 100;

    public override void GiveReward(GameObject player)
    {
        PlayerCurrency currency =
            player.GetComponentInParent<PlayerCurrency>();

        if (currency == null)
        {
            Debug.LogWarning("PlayerCurrency not found!");
            return;
        }

        currency.AddCoins(amount);

        Debug.Log($"Chest Reward: +{amount} Coins");
    }
}