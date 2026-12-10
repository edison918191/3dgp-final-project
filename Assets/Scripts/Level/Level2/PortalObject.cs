using UnityEngine;

public class PortalObject : MonoBehaviour
{
    private PortalManager manager;

    public void Initialize(PortalManager manager)
    {
        this.manager = manager;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (manager == null) return;

        if (other.gameObject.CompareTag("Player"))
        {
            manager.DoTeleport(gameObject, other.gameObject);
        }
    }
}
