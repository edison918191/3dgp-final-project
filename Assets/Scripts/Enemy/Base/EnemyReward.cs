
using UnityEngine;

[RequireComponent(typeof(EnemyHealth))]
public class EnemyReward : MonoBehaviour
{
    [Header("Rewards")]
    [SerializeField] private int xpReward = 50;
    [SerializeField] private int coinReward = 20;

    private EnemyHealth enemyHealth;

    private void Awake()
    {
        enemyHealth = GetComponent<EnemyHealth>();
    }

    private void OnEnable()
    {
        enemyHealth.OnDied += GiveReward;
    }

    private void OnDisable()
    {
        enemyHealth.OnDied -= GiveReward;
    }

    private void GiveReward(GameObject attacker)
    {
        if (attacker == null)
            return;

        PlayerExperience xp =
            attacker.GetComponent<PlayerExperience>();

        PlayerCurrency coins =
            attacker.GetComponent<PlayerCurrency>();

        if (xp != null)
            xp.AddXP(xpReward);

        if (coins != null)
            coins.AddCoins(coinReward);

        Debug.Log($"Enemy reward: {xpReward} XP, {coinReward} Coins");
    }
}
