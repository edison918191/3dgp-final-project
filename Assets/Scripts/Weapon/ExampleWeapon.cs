using UnityEngine;

public class ExampleWeapon : MonoBehaviour
{
    [Header("Weapon Settings")]
    public float damage = 20f;
    public float range = 100f;
    public float fireRate = 0.2f;

    [Header("Ammo")]
    public int magazineSize = 12;
    public int currentAmmo = 12;

    private float nextFireTime;

    // 武器擁有者（Player）
    private GameObject owner;

    // 設定武器擁有者
    public void SetOwner(GameObject newOwner)
    {
        owner = newOwner;
    }

    // 射擊
    public void Fire(Camera playerCamera)
    {
        if (playerCamera == null)
            return;

        // 限制射擊速度
        if (Time.time < nextFireTime)
            return;

        // 檢查子彈
        if (currentAmmo <= 0)
        {
            Debug.Log("Out of ammo!");
            return;
        }

        // 更新下一次可射擊時間
        nextFireTime = Time.time + fireRate;

        // 消耗子彈
        currentAmmo--;

        // 從相機中心向前發射 Raycast
        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        if (Physics.Raycast(ray, out RaycastHit hit, range))
        {
            Debug.Log("Hit: " + hit.collider.name);

            // 檢查是否命中敵人
            ExampleEnemy enemy =
                hit.collider.GetComponentInParent<ExampleEnemy>();

            if (enemy != null)
            {
                // 對敵人造成傷害
                enemy.TakeDamage(damage, owner);
            }
        }

        Debug.Log("Ammo: " + currentAmmo);
    }

    // 重新裝填
    public void Reload()
    {
        currentAmmo = magazineSize;

        Debug.Log("Reloaded!");
    }
}