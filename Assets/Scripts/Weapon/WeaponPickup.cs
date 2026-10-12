using UnityEngine;

public class WeaponPickup : MonoBehaviour, IInteractable
{
    [Header("Weapon")]
    [SerializeField] private int weaponIndex = 1;

    public void Interact(GameObject interactor)
    {
        WeaponManager weaponManager =
            interactor.GetComponent<WeaponManager>();

        if (weaponManager == null)
            return;

        bool unlocked = weaponManager.UnlockWeapon(weaponIndex);

        if (unlocked)
        {
            Debug.Log("Picked up weapon: " + weaponIndex);
            Destroy(gameObject);
        }
    }
}