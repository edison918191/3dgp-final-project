
using UnityEngine;

[RequireComponent(typeof(EnemyHealth))]
[RequireComponent(typeof(EnemyAttack))]
public class ExampleEnemy : MonoBehaviour
{
    [Header("Attack")]
    public float attackRange = 2f;
    public float attackDamage = 10f;
    public float attackInterval = 1f;

    private Transform player;
    private EnemyHealth enemyHealth;
    private EnemyAttack enemyAttack;
    private float nextAttackTime;

    private void Awake()
    {
        enemyHealth = GetComponent<EnemyHealth>();
        enemyAttack = GetComponent<EnemyAttack>();
    }

    private void Start()
    {
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }

    private void Update()
    {
        if (enemyHealth.IsDead || player == null)
            return;

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        if (distance <= attackRange &&
            Time.time >= nextAttackTime)
        {
            bool success = enemyAttack.DealDamage(
                player.gameObject,
                attackDamage
            );

            if (success)
            {
                nextAttackTime =
                    Time.time + attackInterval;

                Debug.Log("Enemy attacked Player!");
            }
        }
    }
}
