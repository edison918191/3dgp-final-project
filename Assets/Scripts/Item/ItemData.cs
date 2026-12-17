using UnityEngine;

[CreateAssetMenu(
    fileName = "ItemData",
    menuName = "Item"
)]
public class ItemData : ScriptableObject
{
    [SerializeField] private string itemName;

    public string ItemName => itemName;
}