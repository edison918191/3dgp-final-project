
using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private Vector3 moveOffset = new Vector3(5f, 0f, 0f);
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float waitTime = 1f;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip movingSound;

    public Vector3 DeltaMovement { get; private set; }

    private Vector3 startPosition;
    private Vector3 endPosition;
    private Vector3 targetPosition;
    private float waitTimer;

    private void Start()
    {
        startPosition = transform.position;
        endPosition = startPosition + moveOffset;
        targetPosition = endPosition;

        if (audioSource != null)
        {
            audioSource.playOnAwake = false;
            audioSource.loop = true;
            audioSource.spatialBlend = 0f;
            audioSource.clip = movingSound;
        }
    }

    private void Update()
    {
        Vector3 previousPosition = transform.position;

        if (waitTimer > 0f)
        {
            waitTimer -= Time.deltaTime;
            DeltaMovement = Vector3.zero;

            StopMovingSound();
            return;
        }

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            moveSpeed * Time.deltaTime
        );

        DeltaMovement = transform.position - previousPosition;

        // 平台正在移動時播放音效
        if (DeltaMovement.sqrMagnitude > 0.00000001f)
        {
            PlayMovingSound();
        }
        else
        {
            StopMovingSound();
        }

        if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
        {
            targetPosition =
                targetPosition == endPosition ? startPosition : endPosition;

            waitTimer = waitTime;

            // 抵達終點後停止音效
            StopMovingSound();
        }
    }

    private void PlayMovingSound()
    {
        if (audioSource == null || movingSound == null)
            return;

        if (!audioSource.isPlaying)
        {
            audioSource.Play();
        }
    }

    private void StopMovingSound()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;

        Gizmos.DrawLine(
            transform.position,
            transform.position + moveOffset
        );

        Gizmos.DrawWireCube(
            transform.position + moveOffset,
            transform.localScale
        );
    }
}
