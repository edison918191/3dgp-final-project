using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Level3CompositionStation : MonoBehaviour
{
    [Header("Visuals")]
    [SerializeField] private GameObject composedCoreVisual;
    [SerializeField] private ParticleSystem composeVfx;
    [SerializeField] private float coreSpinSpeed = 90f;

    [Header("Audio")]
    [SerializeField] private AudioClip composeSfx;
    [SerializeField] private AudioClip pickupSfx;
    [SerializeField, Range(0f, 1f)] private float sfxVolume = 0.85f;

    private bool playerInRange;

    private void Start()
    {
        GetComponent<Collider>().isTrigger = true;
        if (composedCoreVisual != null)
            composedCoreVisual.SetActive(false);
    }

    private void Update()
    {
        if (composedCoreVisual != null && composedCoreVisual.activeSelf)
        {
            composedCoreVisual.transform.Rotate(Vector3.up, coreSpinSpeed * Time.deltaTime, Space.World);
        }

        if (!playerInRange) return;

        var mgr = Level3CompositionManager.Instance;
        if (mgr == null) return;

        UpdatePrompt(mgr);

        if (!mgr.IsInteractPressed()) return;

        if (mgr.CanCompose())
        {
            mgr.ComposeOverrideCore();
            if (composedCoreVisual != null) composedCoreVisual.SetActive(true);
            if (composeVfx != null) composeVfx.Play();
            if (composeSfx != null) AudioSource.PlayClipAtPoint(composeSfx, transform.position, sfxVolume);
            UpdatePrompt(mgr);
        }
        else if (mgr.IsComposedOnBench)
        {
            mgr.TakeComposedCore();
            if (composedCoreVisual != null) composedCoreVisual.SetActive(false);
            if (pickupSfx != null) AudioSource.PlayClipAtPoint(pickupSfx, transform.position, sfxVolume);
            mgr.ClearPrompt();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!IsPlayer(other)) return;
        playerInRange = true;
        var mgr = Level3CompositionManager.Instance;
        if (mgr != null) UpdatePrompt(mgr);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!IsPlayer(other)) return;
        playerInRange = false;
        Level3CompositionManager.Instance?.ClearPrompt();
    }

    private void UpdatePrompt(Level3CompositionManager mgr)
    {
        if (mgr.IsOverrideUsed || mgr.HasOverrideCore)
        {
            mgr.ClearPrompt();
        }
        else if (mgr.IsComposedOnBench)
        {
            mgr.SetPrompt($"[{mgr.InteractKey}] Take OMEGA Override Core");
        }
        else if (mgr.CanCompose())
        {
            mgr.SetPrompt($"[{mgr.InteractKey}] Compose OMEGA Override Core");
        }
        else
        {
            mgr.SetPrompt("Assembly Station: Requires Data Chip + Power Cell");
        }
    }

    private bool IsPlayer(Collider other)
    {
        return other.CompareTag("Player") || other.transform.root.CompareTag("Player");
    }
}