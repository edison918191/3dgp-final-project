using UnityEngine;

public class PortalObject : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            PortalManager.Instance.DoTeleport(gameObject, other.gameObject);
        }
    }
}
