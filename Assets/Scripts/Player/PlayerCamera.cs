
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

    private float yaw;
    private float pitch;

    private void Start()
    {
        if (target != null)
            yaw = target.eulerAngles.y;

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
            Vector3 direction = rotation * Vector3.back;
            float actualDistance = cameraDistance;

            if (Physics.SphereCast(
                cameraPivot.position,
                collisionRadius,
                direction,
                out RaycastHit hit,
                cameraDistance,
                collisionLayers,
                QueryTriggerInteraction.Ignore))
            {
                actualDistance = Mathf.Max(
                    0f,
                    hit.distance - collisionOffset
                );
            }

            transform.position =
                cameraPivot.position + direction * actualDistance;

            transform.rotation = rotation;
        }
    }

    public void ToggleView()
    {
        isFirstPerson = !isFirstPerson;

        Debug.Log("ToggleView called! isFirstPerson = " + isFirstPerson);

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

        // 避免誤將 Player 根物件停用
        if (target != null && playerModel == target.gameObject)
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
