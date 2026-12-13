
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class SlowZone : MonoBehaviour
{
    [Header("Slow Settings")]
    [Range(0.1f, 1f)]
    [SerializeField] private float slowMultiplier = 0.5f;

    private void OnTriggerEnter(Collider other)
    {
        PlayerController player =
            other.GetComponent<PlayerController>();

        if (player == null)
            return;

        player.SetSpeedMultiplier(slowMultiplier);
        Debug.Log("Player entered Slow Zone");
    }

    private void OnTriggerExit(Collider other)
    {
        PlayerController player =
            other.GetComponent<PlayerController>();

        if (player == null)
            return;

        player.SetSpeedMultiplier(1f);
        Debug.Log("Player left Slow Zone");
    }
}
