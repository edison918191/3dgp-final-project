
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopItemUI : MonoBehaviour
{
    [Header("Item UI")]
    [SerializeField] private Image itemIcon;
    [SerializeField] private TMP_Text itemNameText;
    [SerializeField] private TMP_Text priceText;

    [Header("Buy Button")]
    [SerializeField] private Button buyButton;

    private ShopItem item;
    private ShopUI shopUI;
    private int itemIndex;

    public void Setup(ShopItem shopItem, int index, ShopUI ui)
    {
        item = shopItem;
        itemIndex = index;
        shopUI = ui;

        // 商品 Icon
        if (itemIcon != null)
        {
            itemIcon.sprite = item.icon;
            itemIcon.enabled = item.icon != null;
        }

        // 商品名稱
        if (itemNameText != null)
        {
            itemNameText.text = item.itemName;
        }

        // 商品價格
        if (priceText != null)
        {
            priceText.text = item.price.ToString();
        }

        // 購買按鈕
        if (buyButton != null)
        {
            buyButton.onClick.RemoveAllListeners();
            buyButton.onClick.AddListener(OnBuyClicked);
        }
    }

    private void OnBuyClicked()
    {
        if (shopUI == null)
            return;

        shopUI.PurchaseItem(itemIndex);
    }
}
