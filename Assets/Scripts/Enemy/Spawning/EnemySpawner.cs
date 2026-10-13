
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private GameObject[] enemyPrefabs;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private int maxAliveEnemies = 5;
    [SerializeField] private float spawnInterval = 2f;
    [SerializeField] private float respawnCooldown = 5f;
    [SerializeField] private bool spawnOnStart = true;

    [Header("Overlap Check")]
    [SerializeField] private float checkRadius = 1f;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private float retryInterval = 1f;

    private readonly HashSet<EnemyHealth> aliveEnemies =
        new HashSet<EnemyHealth>();

    private bool isSpawning;
    private Coroutine initialSpawnCoroutine;
    private readonly List<Coroutine> respawnCoroutines =
        new List<Coroutine>();

    public int AliveCount => aliveEnemies.Count;

    public event Action<EnemyHealth> OnEnemySpawned;
    public event Action<EnemyHealth> OnEnemyDied;

    private void Start()
    {
        if (spawnOnStart)
        {
            StartSpawning();
        }
    }

    public void StartSpawning()
    {
        if (isSpawning)
            return;

        if (enemyPrefabs == null || enemyPrefabs.Length == 0 ||
            spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogWarning(
                "EnemySpawner: Missing prefabs or spawn points."
            );
            return;
        }

        isSpawning = true;

        // 只在第一次啟動時填滿初始敵人
        if (aliveEnemies.Count == 0 && !hasStartedBefore)
        {
            hasStartedBefore = true;
            initialSpawnCoroutine = StartCoroutine(
                InitialSpawnRoutine()
            );
        }
    }

    private bool hasStartedBefore;

    private IEnumerator InitialSpawnRoutine()
    {
        while (isSpawning &&
               aliveEnemies.Count < maxAliveEnemies)
        {
            if (TrySpawnEnemy())
            {
                yield return new WaitForSeconds(
                    Mathf.Max(0f, spawnInterval)
                );
            }
            else
            {
                yield return new WaitForSeconds(
                    Mathf.Max(0.1f, retryInterval)
                );
            }
        }

        initialSpawnCoroutine = null;
    }

    private bool TrySpawnEnemy()
    {
        if (!isSpawning ||
            aliveEnemies.Count >= maxAliveEnemies)
            return false;

        Transform point = FindAvailableSpawnPoint();

        if (point == null)
            return false;

        GameObject prefab = enemyPrefabs[
            UnityEngine.Random.Range(0, enemyPrefabs.Length)
        ];

        if (prefab == null)
        {
            Debug.LogWarning(
                "EnemySpawner: Enemy prefab is null."
            );
            return false;
        }

        GameObject enemy = Instantiate(
            prefab,
            point.position,
            point.rotation
        );

        EnemyHealth health =
            enemy.GetComponent<EnemyHealth>();

        if (health == null)
        {
            Debug.LogError(
                "EnemySpawner: Spawned enemy has no EnemyHealth."
            );

            Destroy(enemy);
            return false;
        }

        aliveEnemies.Add(health);
        health.OnDied += attacker => HandleEnemyDied(health);

        OnEnemySpawned?.Invoke(health);

        Debug.Log(
            $"Enemy spawned! Alive: {AliveCount}/{maxAliveEnemies}"
        );

        return true;
    }

    private void HandleEnemyDied(EnemyHealth health)
    {
        if (!aliveEnemies.Remove(health))
            return;

        OnEnemyDied?.Invoke(health);

        Debug.Log(
            $"Enemy died! Alive: {AliveCount}/{maxAliveEnemies}"
        );

        if (isSpawning)
        {
            Coroutine routine = StartCoroutine(
                RespawnAfterCooldown()
            );

            respawnCoroutines.Add(routine);
        }
    }

    private IEnumerator RespawnAfterCooldown()
    {
        yield return new WaitForSeconds(
            Mathf.Max(0f, respawnCooldown)
        );

        while (isSpawning &&
               aliveEnemies.Count < maxAliveEnemies)
        {
            if (TrySpawnEnemy())
                yield break;

            yield return new WaitForSeconds(
                Mathf.Max(0.1f, retryInterval)
            );
        }
    }

    private Transform FindAvailableSpawnPoint()
    {
        int startIndex = UnityEngine.Random.Range(
            0, spawnPoints.Length
        );

        for (int i = 0; i < spawnPoints.Length; i++)
        {
            int index =
                (startIndex + i) % spawnPoints.Length;

            Transform point = spawnPoints[index];

            if (point == null)
                continue;

            bool occupied = Physics.CheckSphere(
                point.position,
                checkRadius,
                enemyLayer,
                QueryTriggerInteraction.Ignore
            );

            if (!occupied)
                return point;
        }

        return null;
    }

    public void StopSpawning()
    {
        isSpawning = false;

        if (initialSpawnCoroutine != null)
        {
            StopCoroutine(initialSpawnCoroutine);
            initialSpawnCoroutine = null;
        }

        foreach (Coroutine routine in respawnCoroutines)
        {
            if (routine != null)
                StopCoroutine(routine);
        }

        respawnCoroutines.Clear();

        Debug.Log("EnemySpawner stopped.");
    }

    private void OnDrawGizmosSelected()
    {
        if (spawnPoints == null)
            return;

        Gizmos.color = Color.yellow;

        foreach (Transform point in spawnPoints)
        {
            if (point != null)
            {
                Gizmos.DrawWireSphere(
                    point.position,
                    checkRadius
                );
            }
        }
    }
}
