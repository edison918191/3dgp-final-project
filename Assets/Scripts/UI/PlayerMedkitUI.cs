
using UnityEngine;
using TMPro;

public class PlayerMedkitUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerMedkitInventory medkitInventory;
    [SerializeField] private TMP_Text medkitCountText;

    private void OnEnable()
    {
        if (medkitInventory == null)
            return;

        medkitInventory.OnMedkitsChanged += UpdateMedkitCount;

        UpdateMedkitCount(medkitInventory.CurrentMedkits);
    }

    private void OnDisable()
    {
        if (medkitInventory != null)
        {
            medkitInventory.OnMedkitsChanged -= UpdateMedkitCount;
        }
    }

    private void UpdateMedkitCount(int count)
    {
        medkitCountText.text = $"× {count}";
    }
}
