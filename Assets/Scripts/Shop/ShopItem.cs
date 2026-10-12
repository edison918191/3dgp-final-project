using UnityEngine;

public abstract class ShopItem : ScriptableObject
{
    [Header("Item Information")]
    public string itemName;

    [TextArea]
    public string description;

    public Sprite icon;

    [Min(0)]
    public int price = 100;

    public abstract bool CanPurchase(GameObject buyer);

    // true = 商品成功發放
    // false = 商品發放失敗
    public abstract bool ApplyPurchase(GameObject buyer);
}