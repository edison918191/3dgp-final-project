
using System;
using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private GameObject[] enemyPrefabs;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private int spawnCount = 5;
    [SerializeField] private float spawnInterval = 2f;
    [SerializeField] private bool spawnOnStart = true;

    [Header("Overlap Check")]
    [SerializeField] private float checkRadius = 1f;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private float retryInterval = 1f;

    private bool isSpawning;

    public event Action<EnemyHealth> OnEnemySpawned;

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

        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        isSpawning = true;

        int spawnedCount = 0;

        while (spawnedCount < spawnCount)
        {
            Transform availablePoint = FindAvailableSpawnPoint();

            if (availablePoint == null)
            {
                // 所有生成點都被佔用，稍後再試
                yield return new WaitForSeconds(
                    Mathf.Max(0.1f, retryInterval)
                );

                continue;
            }

            GameObject prefab =
                enemyPrefabs[UnityEngine.Random.Range(
                    0, enemyPrefabs.Length
                )];

            if (prefab == null)
            {
                Debug.LogWarning(
                    "EnemySpawner: Selected enemy prefab is null."
                );
                yield return null;
                continue;
            }

            GameObject enemy = Instantiate(
                prefab,
                availablePoint.position,
                availablePoint.rotation
            );

            EnemyHealth health =
                enemy.GetComponent<EnemyHealth>();

            if (health != null)
            {
                OnEnemySpawned?.Invoke(health);
            }
            else
            {
                Debug.LogWarning(
                    $"Spawned enemy {enemy.name} has no EnemyHealth."
                );
            }

            spawnedCount++;

            Debug.Log(
                $"Enemy spawned: {spawnedCount}/{spawnCount}"
            );

            if (spawnedCount < spawnCount)
            {
                yield return new WaitForSeconds(
                    Mathf.Max(0f, spawnInterval)
                );
            }
        }

        isSpawning = false;
    }

    private Transform FindAvailableSpawnPoint()
    {
        // 隨機決定從哪個 Spawn Point 開始檢查
        int startIndex =
            UnityEngine.Random.Range(0, spawnPoints.Length);

        for (int i = 0; i < spawnPoints.Length; i++)
        {
            int index = (startIndex + i) % spawnPoints.Length;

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
            {
                return point;
            }
        }

        return null;
    }

    private void OnDrawGizmosSelected()
    {
        if (spawnPoints == null)
            return;

        Gizmos.color = Color.yellow;

        foreach (Transform point in spawnPoints)
        {
            if (point == null)
                continue;

            Gizmos.DrawWireSphere(
                point.position,
                checkRadius
            );
        }
    }
}
