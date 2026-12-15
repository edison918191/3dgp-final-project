using UnityEngine;

/// <summary>
/// Creates the Level 3 boss only after the player unlocks the boss gate.
/// Attach this to the same GameObject as BossGate.
/// </summary>
[DisallowMultipleComponent]
public sealed class BossGateOmegaSpawner : MonoBehaviour
{
    [SerializeField] private BossGate bossGate;
    [SerializeField] private GameObject bossPrefab;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private Vector3 fallbackSpawnPosition = new Vector3(0f, 2.7f, 45f);
    [SerializeField] private Vector3 fallbackSpawnEulerAngles = Vector3.zero;
    [SerializeField] private SciFiLightingController lightingController;

    private bool hasSpawned;

    private void Awake()
    {
        if (bossGate == null)
            bossGate = GetComponent<BossGate>();

        if (lightingController == null)
            lightingController = FindAnyObjectByType<SciFiLightingController>();
    }

    private void Update()
    {
        if (hasSpawned || bossGate == null || !bossGate.IsUnlocked)
            return;

        if (bossPrefab == null)
        {
            Debug.LogError("BossGateOmegaSpawner: Assign the OMEGA Core prefab.", this);
            enabled = false;
            return;
        }

        Vector3 position = spawnPoint != null ? spawnPoint.position : fallbackSpawnPosition;
        Quaternion rotation = spawnPoint != null
            ? spawnPoint.rotation
            : Quaternion.Euler(fallbackSpawnEulerAngles);

        hasSpawned = true;
        Instantiate(bossPrefab, position, rotation);

        if (lightingController == null)
            lightingController = FindAnyObjectByType<SciFiLightingController>();

        if (lightingController != null)
            lightingController.SetAlertMode(true);
    }
}