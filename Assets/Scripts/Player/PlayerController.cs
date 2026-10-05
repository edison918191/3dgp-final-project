using UnityEngine;
using UnityEngine.InputSystem;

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


    void Start()
    {
        controller = GetComponent<CharacterController>();
    }


    void Update()
    {
        Move();
        ApplyGravity();
    }


    void Move()
    {
        Vector3 move = new Vector3(
            moveInput.x,
            0f,
            moveInput.y
        );

        float currentSpeed = isSprinting
            ? sprintSpeed
            : moveSpeed;

        controller.Move(
            move * currentSpeed * Time.deltaTime
        );
    }


    void ApplyGravity()
    {
        if (controller.isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -2f;
        }

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 verticalMove =
            Vector3.up * verticalVelocity;

        controller.Move(
            verticalMove * Time.deltaTime
        );
    }


    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }


    public void OnJump(InputValue value)
    {
        if (value.isPressed && controller.isGrounded)
        {
            verticalVelocity =
                Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }


    public void OnSprint(InputValue value)
    {
        isSprinting = value.isPressed;
    }
}