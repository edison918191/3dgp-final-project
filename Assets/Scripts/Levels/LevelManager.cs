
using System;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [Header("Enemy Tracking")]
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private int requiredKills = 10;

    private int killCount;
    private bool killObjectiveCompleted;

    public int KillCount => killCount;
    public int RequiredKills => requiredKills;
    public bool IsKillObjectiveCompleted => killObjectiveCompleted;

    public event Action<int, int> OnKillCountChanged;
    public event Action OnKillObjectiveCompleted;

    private void OnEnable()
    {
        if (enemySpawner != null)
        {
            enemySpawner.OnEnemyDied += HandleEnemyDied;
        }
    }

    private void Start()
    {
        if (enemySpawner == null)
        {
            Debug.LogError(
                "LevelManager: EnemySpawner is not assigned!"
            );
            return;
        }

        Debug.Log(
            $"Kill Objective: 0/{requiredKills}"
        );

        if (requiredKills <= 0)
        {
            CompleteKillObjective();
        }
    }

    private void OnDisable()
    {
        if (enemySpawner != null)
        {
            enemySpawner.OnEnemyDied -= HandleEnemyDied;
        }
    }

    private void HandleEnemyDied(EnemyHealth enemy)
    {
        if (killObjectiveCompleted)
            return;

        killCount++;

        Debug.Log(
            $"Enemies defeated: {killCount}/{requiredKills}"
        );

        OnKillCountChanged?.Invoke(killCount, requiredKills);

        if (killCount >= requiredKills)
        {
            CompleteKillObjective();
        }
    }

    private void CompleteKillObjective()
    {
        if (killObjectiveCompleted)
            return;

        killObjectiveCompleted = true;

        Debug.Log("Kill objective completed!");

        OnKillObjectiveCompleted?.Invoke();
    }
}
