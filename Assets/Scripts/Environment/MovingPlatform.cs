
using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private Vector3 moveOffset = new Vector3(5f, 0f, 0f);
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float waitTime = 1f;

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
    }

    private void Update()
    {
        Vector3 previousPosition = transform.position;

        if (waitTimer > 0f)
        {
            waitTimer -= Time.deltaTime;
            DeltaMovement = Vector3.zero;
            return;
        }

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            moveSpeed * Time.deltaTime
        );

        DeltaMovement = transform.position - previousPosition;

        if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
        {
            targetPosition =
                targetPosition == endPosition ? startPosition : endPosition;

            waitTimer = waitTime;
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
