using UnityEngine;

public class ExampleEnemy : MonoBehaviour, IDamageable
{
    [Header("Health")]
    public float maxHealth = 100f;

    private float currentHealth;
    private bool isDead;

    [Header("Rewards")]
    public int xpReward = 50;
    public int coinReward = 20;

    [Header("Attack")]
    public float attackRange = 2f;
    public float attackDamage = 10f;
    public float attackInterval = 1f;

    private Transform player;
    private float nextAttackTime;

    private void Start()
    {

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }

        currentHealth = maxHealth;
    }

    private void Update()
    {
        if (isDead || player == null)
            return;

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        if (distance <= attackRange && Time.time >= nextAttackTime)
        {
            PlayerHealth health = player.GetComponent<PlayerHealth>();

            if (health != null && !health.IsDead)
            {
                health.TakeDamage(attackDamage);
                nextAttackTime = Time.time + attackInterval;

                Debug.Log("Enemy attacked Player!");
            }
        }
    }

    public void TakeDamage(float damage, GameObject attacker)
    {
        if (isDead) return;

        currentHealth -= damage;

        Debug.Log($"Enemy HP: {currentHealth}");

        if (currentHealth <= 0)
        {
            Die(attacker);
        }
    }

    private void Die(GameObject attacker)
    {
        isDead = true;

        if (attacker != null)
        {
            PlayerExperience xp =
                attacker.GetComponent<PlayerExperience>();

            PlayerCurrency coins =
                attacker.GetComponent<PlayerCurrency>();

            if (xp != null)
                xp.AddXP(xpReward);

            if (coins != null)
                coins.AddCoins(coinReward);
        }

        Debug.Log("Enemy defeated!");

        Destroy(gameObject);
    }
}