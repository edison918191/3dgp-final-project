
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float sprintSpeed = 8f;

    [Header("Jump & Gravity")]
    public float jumpHeight = 1.5f;
    public float gravity = -9.81f;

    private CharacterController controller;
    private Vector2 moveInput;
    private float verticalVelocity;
    private bool isSprinting;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        Move();
    }

    private void Move()
    {
        // WASD movement (temporary world-relative movement)
        Vector3 moveDirection = new Vector3(
            moveInput.x,
            0f,
            moveInput.y
        );

        moveDirection = Vector3.ClampMagnitude(moveDirection, 1f);

        float currentSpeed = isSprinting
            ? sprintSpeed
            : moveSpeed;

        // Ground detection
        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        // Gravity
        verticalVelocity += gravity * Time.deltaTime;

        // Combine horizontal and vertical movement
        Vector3 velocity =
            moveDirection * currentSpeed +
            Vector3.up * verticalVelocity;

        controller.Move(velocity * Time.deltaTime);
    }

    // WASD
    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    // F - Jump
    public void OnJump(InputValue value)
    {
        if (!value.isPressed)
            return;

        if (controller.isGrounded)
        {
            verticalVelocity = Mathf.Sqrt(
                jumpHeight * -2f * gravity
            );
        }
    }

    // Left Shift - Sprint
    public void OnSprint(InputValue value)
    {
        isSprinting = value.isPressed;
    }
}
