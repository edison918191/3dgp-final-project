
using System;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [Header("Enemy Tracking")]
    [SerializeField] private EnemySpawner[] enemySpawners;
    [SerializeField] private int requiredKills = 10;

    private int killCount;
    private bool killObjectiveCompleted;

    public int KillCount => killCount;
    public int RequiredKills => requiredKills;
    public bool IsKillObjectiveCompleted => killObjectiveCompleted;

    public event Action<int, int> OnKillCountChanged;
    public event Action OnKillObjectiveCompleted;


    [Header("Part Tracking")]
    [SerializeField] private int requiredParts = 3;

    private int collectedParts;
    private bool partObjectiveCompleted;

    public int CollectedParts => collectedParts;
    public int RequiredParts => requiredParts;
    public bool IsPartObjectiveCompleted => partObjectiveCompleted;

    public event Action<int, int> OnPartCountChanged;
    public event Action OnPartObjectiveCompleted;

    private void OnEnable()
    {
        if (enemySpawners == null)
            return;

        foreach (EnemySpawner spawner in enemySpawners)
        {
            if (spawner != null)
            {
                spawner.OnEnemyDied += HandleEnemyDied;
            }
        }
    }

    private void Start()
    {
        if (enemySpawners == null || enemySpawners.Length == 0)
        {
            Debug.LogError(
                "LevelManager: No EnemySpawners assigned!"
            );
            return;
        }

        Debug.Log($"Kill Objective: 0/{requiredKills}");

        if (requiredKills <= 0)
        {
            CompleteKillObjective();
        }
    }

    private void OnDisable()
    {
        if (enemySpawners == null)
            return;

        foreach (EnemySpawner spawner in enemySpawners)
        {
            if (spawner != null)
            {
                spawner.OnEnemyDied -= HandleEnemyDied;
            }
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

    public void AddPart(int amount = 1)
    {
        if (partObjectiveCompleted || amount <= 0)
            return;

        collectedParts = Mathf.Min(
            collectedParts + amount,
            requiredParts
        );

        Debug.Log($"Parts collected: {collectedParts}/{requiredParts}");

        OnPartCountChanged?.Invoke(collectedParts, requiredParts);

        if (collectedParts >= requiredParts)
        {
            CompletePartObjective();
        }
    }

    private void CompletePartObjective()
    {
        if (partObjectiveCompleted)
            return;

        partObjectiveCompleted = true;

        Debug.Log("Part objective completed!");

        OnPartObjectiveCompleted?.Invoke();
    }
}
