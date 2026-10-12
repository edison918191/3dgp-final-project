
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInput))]
public class PlayerController : MonoBehaviour
{
    [Header("References")]
    public Transform cameraTransform;
    public Transform playerModel;
    public PlayerCamera playerCamera;

    [Header("Movement")]
    public float moveSpeed = 5f;
    public float sprintSpeed = 8f;
    public float rotationSpeed = 12f;

    [Header("Jump & Gravity")]
    public float jumpHeight = 1.5f;
    public float gravity = -9.81f;

    [Header("Dodge")]
    public float dodgeSpeed = 12f;
    public float dodgeDuration = 0.3f;
    public float dodgeCooldown = 1f;

    [Header("FSM")]
    [SerializeField]
    private PlayerState currentState = PlayerState.Idle;

    public PlayerState CurrentState => currentState;

    private CharacterController controller;
    private PlayerInput playerInput;
    private InputAction sprintAction;
    

    private PlayerHealth playerHealth;
    private PlayerStamina playerStamina;
    private bool isDead;

    private Vector2 moveInput;
    private float verticalVelocity;
    private bool isSprinting;

    private bool isDodging;
    private float dodgeTimer;
    private float nextDodgeTime;
    private Vector3 dodgeDirection;

    

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        playerInput = GetComponent<PlayerInput>();
        playerHealth = GetComponent<PlayerHealth>();
        playerStamina = GetComponent<PlayerStamina>();

        sprintAction = playerInput.actions.FindAction("Player/Sprint");
        

        

        if (sprintAction == null)
        {
            Debug.LogError("找不到 Player/Sprint Action！");
        }

        if (playerHealth == null)
        {
            Debug.LogError("Player 沒有掛 PlayerHealth！");
        }
    }

    private void Start()
    {
        BindCamera();
    }

    private void Update()
    {

        
        if (isDead)
        {
            // 死亡後保留重力
            if (controller.isGrounded && verticalVelocity < 0f)
                verticalVelocity = -2f;

            verticalVelocity += gravity * Time.deltaTime;

            controller.Move(
                Vector3.up * verticalVelocity * Time.deltaTime
            );

            return;
        }

        

        bool wantsSprint = sprintAction != null &&
                   sprintAction.IsPressed();

        bool isMoving = GetMoveDirection().sqrMagnitude > 0.001f;

        isSprinting = false;

        if (wantsSprint &&
            isMoving &&
            !isDodging &&
            playerStamina != null &&
            playerStamina.CanSprint())
        {
            float cost = playerStamina.SprintCostPerSecond * Time.deltaTime;

            if (playerStamina.TryConsumeSprint(cost))
            {
                isSprinting = true;
            }
}

        Move();
        UpdateState();
    }

    private Vector3 GetMoveDirection()
    {
        if (cameraTransform == null)
            return Vector3.zero;

        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        // 忽略相機上下傾斜
        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        // WASD 依照相機方向移動
        Vector3 direction =
            forward * moveInput.y +
            right * moveInput.x;

        return Vector3.ClampMagnitude(direction, 1f);
    }

    private void Move()
    {
        Vector3 moveDirection = GetMoveDirection();

        // Dodge
        if (isDodging)
        {
            dodgeTimer -= Time.deltaTime;
            moveDirection = dodgeDirection;

            if (dodgeTimer <= 0f)
            {
                isDodging = false;
            }
        }

        // 一般移動 / Sprint
        float currentSpeed = isSprinting
            ? sprintSpeed
            : moveSpeed;

        // Dodge 優先使用閃避速度
        if (isDodging)
        {
            currentSpeed = dodgeSpeed;
        }

        // 玩家模型朝移動方向旋轉
        if (moveDirection.sqrMagnitude > 0.001f &&
            playerModel != null)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(moveDirection);

            playerModel.rotation = Quaternion.Slerp(
                playerModel.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        // 地面偵測
        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        // 重力
        verticalVelocity += gravity * Time.deltaTime;

        // 合併水平與垂直移動
        Vector3 velocity =
            moveDirection * currentSpeed +
            Vector3.up * verticalVelocity;

        controller.Move(velocity * Time.deltaTime);
    }

    private void UpdateState()
    {
        PlayerState nextState;

        if (isDodging)
        {
            nextState = PlayerState.Dodging;
        }
        else if (!controller.isGrounded)
        {
            nextState = verticalVelocity > 0f
                ? PlayerState.Jumping
                : PlayerState.Falling;
        }
        else if (GetMoveDirection().sqrMagnitude > 0.001f)
        {
            nextState = PlayerState.Moving;
        }
        else
        {
            nextState = PlayerState.Idle;
        }

        ChangeState(nextState);
    }

    private void ChangeState(PlayerState newState)
    {
        if (currentState == newState)
            return;

        Debug.Log(
            $"Player State: {currentState} -> {newState}"
        );

        currentState = newState;
    }

    public void OnMove(InputValue value)
    {
        if (isDead)
            return;

        moveInput = value.Get<Vector2>();
    }

    public void OnJump(InputValue value)
    {
        if (isDead || !value.isPressed || isDodging)
            return;

        if (controller.isGrounded)
        {
            verticalVelocity = Mathf.Sqrt(
                jumpHeight * -2f * gravity
            );
        }
    }

    public void OnDodge(InputValue value)
    {
        if (isDead || !value.isPressed)
            return;

        if (isDodging || Time.time < nextDodgeTime)
            return;

        if (!controller.isGrounded)
            return;

        if (playerStamina == null ||
            !playerStamina.TryConsume(playerStamina.DodgeCost))
            return;

        dodgeDirection = GetMoveDirection();

        if (dodgeDirection.sqrMagnitude < 0.001f)
        {
            dodgeDirection = playerModel != null
                ? playerModel.forward
                : transform.forward;

            dodgeDirection.y = 0f;
        }

        dodgeDirection.Normalize();

        isDodging = true;
        dodgeTimer = dodgeDuration;
        nextDodgeTime = Time.time + dodgeCooldown;
    }

    public void OnSwitchView(InputValue value)
    {
        if (isDead || !value.isPressed)
            return;

        if (playerCamera != null)
        {
            playerCamera.ToggleView();
        }
    }

    private void OnEnable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnDied += HandleDeath;
        }
    }

    private void OnDisable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnDied -= HandleDeath;
        }
    }

    private void HandleDeath()
    {
        isDead = true;

        moveInput = Vector2.zero;
        isSprinting = false;
        isDodging = false;

        ChangeState(PlayerState.Dead);
    }

    private void BindCamera()
    {
        Camera mainCamera = Camera.main;

        if (mainCamera == null)
        {
            Debug.LogError("找不到 Main Camera！");
            return;
        }

        cameraTransform = mainCamera.transform;
        playerCamera = mainCamera.GetComponent<PlayerCamera>();

        if (playerCamera == null)
        {
            Debug.LogError("Main Camera 沒有掛 PlayerCamera！");
            return;
        }

        // 自動尋找 Player 底下的子物件
        playerModel = transform.Find("PlayerModel");
        Transform cameraPivot = transform.Find("CameraPivot");

        if (playerModel == null || cameraPivot == null)
        {
            Debug.LogError("找不到 PlayerModel 或 CameraPivot！");
            return;
        }

        // 自動連接 Camera
        playerCamera.SetTarget(
            transform,
            cameraPivot,
            playerModel
        );
    }
}
