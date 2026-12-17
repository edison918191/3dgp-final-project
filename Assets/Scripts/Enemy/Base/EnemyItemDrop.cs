using UnityEngine;

[RequireComponent(typeof(EnemyHealth))]
public class EnemyItemDrop : MonoBehaviour
{
    [SerializeField] private ItemObject itemToDrop;
    [SerializeField, Range(0f, 1f)] private float dropChance;
    
    private EnemyHealth enemyHealth;

    private void Awake()
    {
        enemyHealth = GetComponent<EnemyHealth>();
    }

    private void OnEnable()
    {
        enemyHealth.OnDied += DropItem;
    }

    private void OnDisable()
    {
        enemyHealth.OnDied -= DropItem;
    }

    private void DropItem(GameObject obj)
    {
        if (ItemLimitation.Instance == null)
        {
            SpwanItem();
            return;
        }

        // get limitation
        if (ItemLimitation.Instance.IsInLimit(itemToDrop.ItemData)) return;

        // get chance
        if (GetChance(dropChance))
        {
            SpwanItem();
            ItemLimitation.Instance.IncreaseItemCount(itemToDrop.ItemData);
        }
    }

    private void SpwanItem()
    {
        Instantiate(itemToDrop, transform.position + Vector3.up * 0.5f, Quaternion.identity);
    }

    private bool GetChance(float probability)
    {
        if (probability <= 0f) return false;
        if (probability >= 1f) return true;

        float dropValue = Random.value;
        return dropValue < probability;
    }
}