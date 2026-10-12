
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopItemUI : MonoBehaviour
{
    [SerializeField] private TMP_Text itemText;
    [SerializeField] private Button buyButton;

    private ShopItem item;
    private ShopUI shopUI;
    private int itemIndex;

    public void Setup(ShopItem shopItem, int index, ShopUI ui)
    {
        item = shopItem;
        itemIndex = index;
        shopUI = ui;

        itemText.text = item.itemName + " - " + item.price + " Coins";

        buyButton.onClick.RemoveAllListeners();
        buyButton.onClick.AddListener(OnBuyClicked);
    }

    private void OnBuyClicked()
    {
        if (shopUI == null)
            return;

        shopUI.PurchaseItem(itemIndex);
    }
}
