using UnityEngine;

public class ShopInteraction : MonoBehaviour, IInteractable
{
    [SerializeField] private ShopUI shopUI;
    [SerializeField] private ShopController shopController;

    public void Interact(GameObject interactor)
    {
        if (shopUI == null || shopController == null)
            return;

        shopUI.Open(shopController, interactor);
    }
}