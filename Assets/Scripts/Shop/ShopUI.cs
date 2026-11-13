
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class ShopUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject shopPanel;
    [SerializeField] private Transform itemContainer;
    [SerializeField] private ShopItemUI itemButtonPrefab;
    [SerializeField] private TMP_Text coinsText;


    private ShopController currentShop;
    private GameObject currentPlayer;
    private PlayerInput playerInput;
    private PlayerCurrency playerCurrency;

    public bool IsOpen { get; private set; }

    private void Awake()
    {
        if (shopPanel != null)
            shopPanel.SetActive(false);
    }

    public void Open(ShopController shop, GameObject player)
    {
        if (IsOpen || shopPanel == null || shop == null || player == null)
            return;

        if (itemContainer == null || itemButtonPrefab == null)
        {
            Debug.LogError("ShopUI: ItemContainer or ItemButtonPrefab is missing!");
            return;
        }

        currentShop = shop;
        currentPlayer = player;
        playerInput = player.GetComponent<PlayerInput>();

        playerCurrency = player.GetComponent<PlayerCurrency>();
        UpdateCoinsText();      

        // 清除上次產生的商品按鈕
        foreach (Transform child in itemContainer)
        {
            Destroy(child.gameObject);
        }

        Debug.Log("Shop Item Count: " + currentShop.Items.Count);
        Debug.Log("Item Container: " + itemContainer.name);
        Debug.Log("Item Prefab: " + itemButtonPrefab.name);
        // 根據 ShopController 的商品清單產生按鈕
        for (int i = 0; i < currentShop.Items.Count; i++)
        {
            ShopItem item = currentShop.Items[i];

            if (item == null)
                continue;

            ShopItemUI itemUI = Instantiate(itemButtonPrefab, itemContainer);
            
            Debug.Log("Created Shop Item: " + itemUI.name);

            itemUI.Setup(item, i, this);
        }

        IsOpen = true;
        shopPanel.SetActive(true);

        if (playerInput != null)
            playerInput.DeactivateInput();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("Shop Opened");
    }

    public void PurchaseItem(int itemIndex)
    {
        if (!IsOpen || currentShop == null || currentPlayer == null)
            return;

        bool success = currentShop.PurchaseByIndex(currentPlayer, itemIndex);

        if (success)
        {
            UpdateCoinsText();
        }

        if (success)
            Debug.Log("Shop UI: Purchase successful!");
        else
            Debug.Log("Shop UI: Purchase failed!");

        
    }

    public void Close()
    {
        if (!IsOpen)
            return;

        IsOpen = false;
        shopPanel.SetActive(false);

        if (playerInput != null)
            playerInput.ActivateInput();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        currentShop = null;
        currentPlayer = null;
        playerInput = null;

        Debug.Log("Shop Closed");

        playerCurrency = null;
    }

    private void Update()
    {
        if (!IsOpen)
            return;

        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Close();
        }
    }

    private void UpdateCoinsText()
    {
        if (coinsText == null || playerCurrency == null)
            return;

        coinsText.text = "Coins: " + playerCurrency.CurrentCoins;
    }
}
