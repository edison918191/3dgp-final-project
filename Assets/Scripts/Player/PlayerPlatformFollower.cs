
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerPlatformFollower : MonoBehaviour
{
    [Header("Platform Detection")]
    [SerializeField] private float groundCheckDistance = 0.3f;
    [SerializeField] private LayerMask platformLayers = ~0;

    private CharacterController controller;
    private MovingPlatform currentPlatform;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void LateUpdate()
    {
        DetectPlatform();

        if (currentPlatform != null)
        {
            controller.Move(currentPlatform.DeltaMovement);
        }
    }

    private void DetectPlatform()
    {
        currentPlatform = null;

        // 計算 CharacterController 腳底的世界座標
        Vector3 worldCenter =
            transform.TransformPoint(controller.center);

        float bottomY =
            worldCenter.y - controller.height * 0.5f;

        // 從腳底稍微上方開始偵測
        Vector3 origin = new Vector3(
            worldCenter.x,
            bottomY + 0.2f,
            worldCenter.z
        );

        if (Physics.Raycast(
            origin,
            Vector3.down,
            out RaycastHit hit,
            groundCheckDistance + 0.2f,
            platformLayers,
            QueryTriggerInteraction.Ignore))
        {
            currentPlatform =
                hit.collider.GetComponentInParent<MovingPlatform>();
        }
    }

    private void OnDrawGizmosSelected()
    {
        CharacterController cc =
            GetComponent<CharacterController>();

        if (cc == null)
            return;

        Vector3 center = transform.TransformPoint(cc.center);

        float bottomY = center.y - cc.height * 0.5f;

        Vector3 origin = new Vector3(
            center.x,
            bottomY + 0.2f,
            center.z
        );

        Gizmos.color = Color.green;

        Gizmos.DrawLine(
            origin,
            origin + Vector3.down * (groundCheckDistance + 0.2f)
        );
    }
}
