
using UnityEngine;

public class BossTriggerZone : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BossHealthUI bossHealthUI;
    [SerializeField] private BossHealth bossHealth;

    private void Start()
    {
        if (bossHealthUI != null)
        {
            bossHealthUI.Hide();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (bossHealth == null || bossHealth.IsDead)
            return;

        if (bossHealthUI != null)
        {
            bossHealthUI.Show();
        }

        Debug.Log("Player entered Boss Area!");
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        // Boss 死亡後，交給 BossHealth 控制 UI 消失時間
        if (bossHealth != null && bossHealth.IsDead)
            return;

        if (bossHealthUI != null)
        {
            bossHealthUI.Hide();
        }

        Debug.Log("Player left Boss Area!");
    }
}
