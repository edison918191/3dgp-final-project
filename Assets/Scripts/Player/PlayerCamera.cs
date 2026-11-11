
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCamera : MonoBehaviour
{
    [Header("References")]
    public Transform target;
    public Transform cameraPivot;
    public GameObject playerModel;

    [Header("Camera Settings")]
    public float mouseSensitivity = 0.15f;
    public float cameraDistance = 4f;
    public float minPitch = -35f;
    public float maxPitch = 70f;

    [Header("Camera Collision")]
    public float collisionRadius = 0.2f;
    public float collisionOffset = 0.1f;
    public LayerMask collisionLayers;

    [Header("View Mode")]
    public bool isFirstPerson = false;

    [Header("Aim Settings")]
    public float aimCameraDistance = 2f;
    public float aimSmoothSpeed = 8f;

    [Header("Shoulder Offset")]
    public float normalShoulderOffset = 0.5f;
    public float aimShoulderOffset = 1.0f;

    private float currentShoulderOffset;

    private float yaw;
    private float pitch;

    private bool isAiming;
    private float currentCameraDistance;

    private void Start()
    {
        if (target != null)
            yaw = target.eulerAngles.y;

        currentCameraDistance = cameraDistance;

        UpdatePlayerModelVisibility();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void LateUpdate()
    {
        if (target == null || cameraPivot == null)
            return;

        Vector2 mouseDelta = Mouse.current != null
            ? Mouse.current.delta.ReadValue()
            : Vector2.zero;

        yaw += mouseDelta.x * mouseSensitivity;
        pitch -= mouseDelta.y * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);

        if (isFirstPerson)
        {
            transform.position = cameraPivot.position;
            transform.rotation = rotation;
        }
        
        else
        {
            float targetDistance = isAiming
                ? aimCameraDistance
                : cameraDistance;

            float targetShoulderOffset = isAiming
                ? aimShoulderOffset
                : normalShoulderOffset;

            float smoothFactor =
                1f - Mathf.Exp(-aimSmoothSpeed * Time.deltaTime);

            // 平滑調整鏡頭距離
            currentCameraDistance = Mathf.Lerp(
                currentCameraDistance,
                targetDistance,
                smoothFactor
            );

            // 平滑調整鏡頭左右位置
            currentShoulderOffset = Mathf.Lerp(
                currentShoulderOffset,
                targetShoulderOffset,
                smoothFactor
            );

            // 鏡頭旋轉
            Vector3 direction = rotation * Vector3.back;

            // 以角色為中心，向右偏移鏡頭
            Vector3 shoulderOffset =
                rotation * Vector3.right * currentShoulderOffset;

            Vector3 pivotPosition = cameraPivot.position;

            // 理想鏡頭位置
            Vector3 desiredPosition =
                pivotPosition +
                shoulderOffset +
                direction * currentCameraDistance;

            // 從角色位置朝鏡頭位置偵測障礙物
            Vector3 cameraVector = desiredPosition - pivotPosition;
            float cameraLength = cameraVector.magnitude;

            if (cameraLength > 0.001f &&
                Physics.SphereCast(
                    pivotPosition,
                    collisionRadius,
                    cameraVector.normalized,
                    out RaycastHit hit,
                    cameraLength,
                    collisionLayers,
                    QueryTriggerInteraction.Ignore))
            {
                float safeDistance = Mathf.Max(
                    0f,
                    hit.distance - collisionOffset
                );

                desiredPosition =
                    pivotPosition +
                    cameraVector.normalized * safeDistance;
            }

            transform.position = desiredPosition;
            transform.rotation = rotation;
        }

    }

    public void SetAiming(bool aiming)
    {
        isAiming = aiming;
    }

    public void ToggleView()
    {
        isFirstPerson = !isFirstPerson;

        Debug.Log(
            "ToggleView called! isFirstPerson = " + isFirstPerson
        );

        UpdatePlayerModelVisibility();
    }

    public void SetTarget(
        Transform newTarget,
        Transform newCameraPivot,
        Transform newPlayerModel)
    {
        target = newTarget;
        cameraPivot = newCameraPivot;

        playerModel = newPlayerModel != null
            ? newPlayerModel.gameObject
            : null;

        if (target != null)
            yaw = target.eulerAngles.y;

        UpdatePlayerModelVisibility();
    }

    private void UpdatePlayerModelVisibility()
    {
        if (playerModel == null)
            return;

        if (target != null &&
            playerModel == target.gameObject)
        {
            Debug.LogError(
                "Player Model 不可以指向 Player 根物件！"
            );
            return;
        }

        playerModel.SetActive(!isFirstPerson);
    }

    private void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
