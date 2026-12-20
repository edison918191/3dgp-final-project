using UnityEngine;

public class BossVictoryTrigger : MonoBehaviour
{
    [SerializeField] private string victoryMessage = "BOSS DEFEATED";

    private EnemyHealth enemyHealth;
    private OmegaCoreAI omegaCore;
    private DestroyerHealth destroyerHealth;
    private bool triggered;

    private void Awake()
    {
        enemyHealth = GetComponent<EnemyHealth>();
        omegaCore = GetComponent<OmegaCoreAI>();
        destroyerHealth = GetComponent<DestroyerHealth>();
    }

    private void OnEnable()
    {
        if (enemyHealth != null)
            enemyHealth.OnDied += HandleEnemyHealthDied;
    }

    private void OnDisable()
    {
        if (enemyHealth != null)
            enemyHealth.OnDied -= HandleEnemyHealthDied;
    }

    private void Update()
    {
        if (triggered) return;

        if (omegaCore != null && omegaCore.CurrentState == OmegaCoreAI.CoreState.Dead)
        {
            NotifyBossDefeated();
        }
        else if (enemyHealth != null && enemyHealth.IsDead)
        {
            NotifyBossDefeated();
        }
        else if (destroyerHealth != null && destroyerHealth.IsDead)
        {
            NotifyBossDefeated();
        }
    }

    private void HandleEnemyHealthDied(GameObject attacker)
    {
        NotifyBossDefeated();
    }

    /// <summary>
    /// 若其他關卡有自訂 Boss 腳本且未使用 EnemyHealth，可在其死亡函式呼叫此方法。
    /// </summary>
    public void NotifyBossDefeated()
    {
        if (triggered) return;
        triggered = true;

        if (LevelEndUIManager.Instance != null)
            LevelEndUIManager.Instance.TriggerVictory(victoryMessage);
        else
            Debug.LogWarning("BossVictoryTrigger: 場景中找不到 LevelEndUIManager。", this);
    }
}