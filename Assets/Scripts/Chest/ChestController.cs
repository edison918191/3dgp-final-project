
using System.Collections;
using UnityEngine;

public class ChestController : MonoBehaviour, IInteractable
{
    public enum ChestState
    {
        Closed,
        Opened
    }

    [Header("Chest State")]
    [SerializeField] private ChestState currentState = ChestState.Closed;

    [Header("Chest Reward")]
    [SerializeField] private ChestRewardData reward;

    [Header("Audio")]
    [SerializeField] private AudioClip openSound;
    [SerializeField, Range(0f, 1f)] private float openSoundVolume = 1f;

    public bool IsOpened => currentState == ChestState.Opened;

    public void SetReward(ChestRewardData newReward)
    {
        if (IsOpened)
            return;

        reward = newReward;
    }

    public void Interact(GameObject interactor)
    {
        if (IsOpened)
            return;

        StartCoroutine(OpenChestRoutine(interactor));
    }

    private IEnumerator OpenChestRoutine(GameObject interactor)
    {
        if (reward == null)
        {
            Debug.LogWarning(
                $"{gameObject.name}: Chest reward is not assigned!"
            );
            yield break;
        }

        // 立即標記為已開啟，避免重複互動
        currentState = ChestState.Opened;

        Debug.Log($"{gameObject.name}: Chest opened!");

        // 播放音效並等待播放完成
        if (openSound != null)
        {
            AudioSource.PlayClipAtPoint(
                openSound,
                transform.position,
                openSoundVolume
            );

            yield return new WaitForSeconds(openSound.length);
        }

        // 發放獎勵
        reward.GiveReward(interactor);

        // 顯示獎勵 UI
        ChestRewardUI rewardUI =
            FindFirstObjectByType<ChestRewardUI>();

        if (rewardUI != null)
        {
            rewardUI.ShowReward(reward.RewardName);
        }

        // 寶箱消失
        Destroy(gameObject);
    }
}
