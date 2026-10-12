using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    private IInteractable currentInteractable;
    private PlayerHealth playerHealth;

    private void Awake()
    {
        playerHealth = GetComponent<PlayerHealth>();
    }

    public void OnInteract(InputValue value)
    {
        if (!value.isPressed)
            return;

        if (playerHealth != null && playerHealth.IsDead)
            return;

        currentInteractable?.Interact(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        IInteractable interactable =
            other.GetComponentInParent<IInteractable>();

        if (interactable != null)
        {
            currentInteractable = interactable;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        IInteractable interactable =
            other.GetComponentInParent<IInteractable>();

        if (interactable != null &&
            currentInteractable == interactable)
        {
            currentInteractable = null;
        }
    }
}