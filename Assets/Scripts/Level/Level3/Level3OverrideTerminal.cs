using System.Collections;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider))]
public class Level3OverrideTerminal : MonoBehaviour
{
    [Header("Effect: Damage OMEGA Core")]
    [SerializeField, Min(0f)] private float bossDamage = 800f;
    [SerializeField, Min(0.05f)] private float bossCheckInterval = 0.2f;

    [Header("Effect: Disable Barriers / Objects (Optional)")]
    [SerializeField] private GameObject[] objectsToDisable;

    [Header("Visuals & Audio")]
    [SerializeField] private GameObject insertedCoreVisual;
    [SerializeField] private float insertedCoreSpinSpeed = 90f;
    [SerializeField] private ParticleSystem activateVfx;
    [SerializeField] private AudioClip activateSfx;
    [SerializeField, Range(0f, 1f)] private float sfxVolume = 0.9f;

    [Header("Extra Hook (Optional)")]
    [SerializeField] private UnityEvent onOverrideActivated;

    private bool playerInRange;
    private GameObject playerObject;
    private bool damageApplied;

    private void Start()
    {
        GetComponent<Collider>().isTrigger = true;
        if (insertedCoreVisual != null)
            insertedCoreVisual.SetActive(false);
    }

    private void Update()
    {
        if (insertedCoreVisual != null && insertedCoreVisual.activeSelf)
        {
            insertedCoreVisual.transform.Rotate(Vector3.up, insertedCoreSpinSpeed * Time.deltaTime, Space.World);
        }

        if (!playerInRange) return;

        var mgr = Level3CompositionManager.Instance;
        if (mgr == null) return;

        UpdatePrompt(mgr);

        if (mgr.HasOverrideCore && mgr.IsInteractPressed())
        {
            ActivateOverride(mgr);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!IsPlayer(other)) return;
        playerInRange = true;
        playerObject = other.transform.root.gameObject;
        var mgr = Level3CompositionManager.Instance;
        if (mgr != null) UpdatePrompt(mgr);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!IsPlayer(other)) return;
        playerInRange = false;
        Level3CompositionManager.Instance?.ClearPrompt();
    }

    private void ActivateOverride(Level3CompositionManager mgr)
    {
        if (!mgr.ConsumeOverrideCore()) return;

        if (insertedCoreVisual != null)
            insertedCoreVisual.SetActive(true);

        if (activateVfx != null)
            activateVfx.Play();

        if (activateSfx != null)
            AudioSource.PlayClipAtPoint(activateSfx, transform.position, sfxVolume);

        if (bossDamage > 0f && !damageApplied)
        {
            OmegaCoreAI existingBoss = FindAnyObjectByType<OmegaCoreAI>();
            if (existingBoss != null)
            {
                ApplyBossDamage(existingBoss);
            }
            else
            {
                StartCoroutine(WaitForBossAndDamage());
            }
        }

        if (objectsToDisable != null)
        {
            foreach (GameObject obj in objectsToDisable)
            {
                if (obj != null) obj.SetActive(false);
            }
        }

        onOverrideActivated?.Invoke();
        mgr.ClearPrompt();
    }

    private IEnumerator WaitForBossAndDamage()
    {
        WaitForSeconds wait = new WaitForSeconds(bossCheckInterval);
        OmegaCoreAI spawnedBoss = null;

        while (spawnedBoss == null)
        {
            yield return wait;
            spawnedBoss = FindAnyObjectByType<OmegaCoreAI>();
        }

        // 等 1 幀讓 OmegaCoreAI.Start() 完成 BossHealthUI 初始化
        yield return null;

        ApplyBossDamage(spawnedBoss);
    }

    private void ApplyBossDamage(OmegaCoreAI boss)
    {
        if (damageApplied || boss == null || boss.CurrentState == OmegaCoreAI.CoreState.Dead)
            return;

        damageApplied = true;
        boss.TakeDamage(bossDamage, playerObject);
    }

    private void UpdatePrompt(Level3CompositionManager mgr)
    {
        if (mgr.IsOverrideUsed)
        {
            mgr.ClearPrompt();
        }
        else if (mgr.HasOverrideCore)
        {
            mgr.SetPrompt($"[{mgr.InteractKey}] Insert OMEGA Override Core");
        }
        else
        {
            mgr.SetPrompt("Override Terminal: Requires OMEGA Override Core");
        }
    }

    private bool IsPlayer(Collider other)
    {
        return other.CompareTag("Player") || other.transform.root.CompareTag("Player");
    }
}