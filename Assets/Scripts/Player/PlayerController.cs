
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

    [Header("Animation")]
    [SerializeField] private Animator playerAnimator;

    [Header("Movement")]
    public float moveSpeed = 5f;
    public float sprintSpeed = 8f;
    public float rotationSpeed = 12f;

    [Header("Slow Zone")]
    [SerializeField] private float speedMultiplier = 1f;

    public void SetSpeedMultiplier(float multiplier)
    {
        speedMultiplier = Mathf.Max(0f, multiplier);
    }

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
    private InputAction aimAction;
    private InputAction fireAction;

    [Header("Fire Animation")]
    [SerializeField] private float fireAimDuration = 0.25f;

    private float fireAimUntil;
    

    private PlayerHealth playerHealth;
    private PlayerStamina playerStamina;
    private bool isDead;

    private Vector2 moveInput;
    private float verticalVelocity;
    private bool isSprinting;
    private bool isAiming;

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

        if (playerAnimator == null)
        {
            playerAnimator = GetComponentInChildren<Animator>();
        }

        if (playerAnimator == null)
        {
            Debug.LogError("找不到 Player Animator！");
        }

        sprintAction = playerInput.actions.FindAction("Player/Sprint");

        aimAction = playerInput.actions.FindAction("Player/Aim");

        fireAction = playerInput.actions.FindAction("Player/Fire");

        if (fireAction == null)
        {
            Debug.LogError("找不到 Player/Fire Action！");
        }

        if (aimAction == null)
        {
            Debug.LogError("找不到 Player/Aim Action！");
        }
        

        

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

        if (playerAnimator != null)
        {
            playerAnimator.SetBool(
                "IsGrounded",
                controller.isGrounded
            );
        }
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

        // 右鍵瞄準
        isAiming = aimAction != null && aimAction.IsPressed();

        // 左鍵點擊時，短暫維持瞄準動畫
        if (fireAction != null && fireAction.WasPressedThisFrame())
        {
            fireAimUntil = Time.time + fireAimDuration;
        }

        // 左鍵持續按住
        bool isFiring = fireAction != null && fireAction.IsPressed();

        // 右鍵或左鍵都可以觸發瞄準動畫
        bool shouldPlayAimAnimation =
            isAiming || isFiring || Time.time < fireAimUntil;

        // 只有右鍵才會拉近鏡頭
        if (playerCamera != null)
        {
            playerCamera.SetAiming(isAiming);
        }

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
        UpdateAnimation(shouldPlayAimAnimation);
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

                if (playerAnimator != null)
                {
                    playerAnimator.SetBool("IsDodging", false);
                }
            }
        }

        // 一般移動 / Sprint，套用減速倍率
        float currentSpeed = (isSprinting
            ? sprintSpeed
            : moveSpeed) * speedMultiplier;

        // Dodge 保持原本速度
        if (isDodging)
        {
            currentSpeed = dodgeSpeed;
        }

        
        if (playerModel != null)
        {
            bool isFiring = fireAction != null && fireAction.IsPressed();

            Vector3 facingDirection = Vector3.zero;

            if ((isFiring || isAiming) && cameraTransform != null)
            {
                // 射擊或瞄準時，面向相機前方
                facingDirection = cameraTransform.forward;
                facingDirection.y = 0f;
            }
            else if (moveDirection.sqrMagnitude > 0.001f)
            {
                // 一般移動時，面向移動方向
                facingDirection = moveDirection;
            }

            if (facingDirection.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation =
                    Quaternion.LookRotation(facingDirection.normalized);

                playerModel.rotation = Quaternion.Slerp(
                    playerModel.rotation,
                    targetRotation,
                    rotationSpeed * Time.deltaTime
                );
            }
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

            if (playerAnimator != null)
            {
                playerAnimator.SetBool("IsGrounded", false);
                playerAnimator.SetTrigger("Jump");
            }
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

        // 播放 Dodge 動畫
        if (playerAnimator != null)
        {
            playerAnimator.SetBool("IsDodging", true);
            playerAnimator.SetTrigger("Dodge");
        }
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

        // 停止玩家移動及操作
        moveInput = Vector2.zero;
        isSprinting = false;
        isDodging = false;
        isAiming = false;

        fireAimUntil = 0f;

        // 停止右鍵瞄準鏡頭
        if (playerCamera != null)
        {
            playerCamera.SetAiming(false);
        }

        // 播放死亡動畫
        if (playerAnimator != null)
        {
            playerAnimator.SetBool("IsAiming", false);
            playerAnimator.SetBool("IsDodging", false);

            playerAnimator.ResetTrigger("Jump");
            playerAnimator.ResetTrigger("Dodge");

            playerAnimator.SetFloat("Speed", 0f);
            playerAnimator.SetBool("IsDead", true);
        }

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

    
    
    
    private void UpdateAnimation(bool shouldPlayAimAnimation)
    {
        if (playerAnimator == null)
            return;

        float speed = 0f;

        if (isSprinting)
        {
            speed = 2f;
        }
        else if (GetMoveDirection().sqrMagnitude > 0.001f)
        {
            speed = 1f;
        }

        playerAnimator.SetFloat("Speed", speed);
        playerAnimator.SetBool("IsAiming", shouldPlayAimAnimation);

        playerAnimator.SetBool(
            "IsGrounded",
            controller.isGrounded
        );
    }



}
