using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerTeleport : MonoBehaviour
{
    private CharacterController controller;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    public void DoTeleport(Vector3 location)
    {
        controller.enabled = false;
        transform.position = location;
        controller.enabled = true;
    }
}
