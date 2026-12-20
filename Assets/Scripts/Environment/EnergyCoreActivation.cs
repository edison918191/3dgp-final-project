
using UnityEngine;
using UnityEngine.Events;

public class EnergyCoreActivation : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public GameObject energyCore;
    public GameObject energyPlatform;

    [Header("Interaction")]
    public float pickupDistance = 1.8f;
    public float activationDistance = 2f;

    [Header("Animation")]
    public float floatHeight = 0.15f;
    public float floatSpeed = 2f;
    public float coreOffset = 0.5f;

    [Header("Ability")]
    public UnityEvent onActivated;

    private bool hasCore = false;
    private bool activated = false;

    private Vector3 initialPosition;
    private Vector3 activatedPosition;

    void Start()
    {
        initialPosition = energyCore.transform.position;
    }

    void Update()
    {
        if (player == null)
            return;

        if (activated)
        {
            AnimateCore(activatedPosition);
            return;
        }

        if (!hasCore)
        {
            AnimateCore(initialPosition);

            float distance = Vector3.Distance(
                player.position,
                energyCore.transform.position
            );

            if (distance <= pickupDistance)
            {
                PickupCore();
            }
        }
        else
        {
            float distance = Vector3.Distance(
                player.position,
                energyPlatform.transform.position
            );

            if (distance <= activationDistance)
            {
                ActivatePlatform();
            }
        }
    }

    void AnimateCore(Vector3 center)
    {
        float offset =
            Mathf.Sin(Time.time * floatSpeed) * floatHeight;

        energyCore.transform.position =
            center + Vector3.up * offset;
    }

    void PickupCore()
    {
        hasCore = true;
        energyCore.SetActive(false);

        Debug.Log("Energy Core collected!");
    }

    void ActivatePlatform()
    {
        activated = true;
        hasCore = false;

        Renderer platformRenderer =
            energyPlatform.GetComponent<Renderer>();

        activatedPosition = energyPlatform.transform.position;

        activatedPosition.y =
            platformRenderer.bounds.max.y + coreOffset;

        energyCore.transform.position = activatedPosition;
        energyCore.SetActive(true);

        onActivated?.Invoke();

        Debug.Log("Energy Platform activated!");
    }
}
