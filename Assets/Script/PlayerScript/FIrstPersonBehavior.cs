using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class FirstPersonController : MonoBehaviour
{
    // Component

    public CharacterController controller;

    public Camera playerCamera;

    private bool ishit = false;
    // Movement Settings

    public float moveSpeed = 5f;

    public float jumpHeight = 2f;

    public float gravity = -20f;


    // Camera Settings

    public float mouseSensitivity = 0.15f;

    public float maxLookAngle = 60f;


    // Variables

    private Vector3 _moveDirection;

    private float _verticalVelocity;

    private float _cameraRotationX;




    void Start()
    {
        GetCharacterController();

        LockCursor();


    }


    void Update()
    {
        GetMovementInput();

        LookAround();

        ApplyGravity();

        Jump();

        MovePlayer();
    }


    // 1. 获得 CharacterController

    void GetCharacterController()
    {
        controller =
            GetComponent<CharacterController>();
    }


    // 2. 锁定鼠标
    void LockCursor()
    {
        Cursor.lockState =
            CursorLockMode.Locked;

        Cursor.visible = false;
    }


    // 3. 读取 WASD Input
    void GetMovementInput()
    {
        float horizontal = 0f;
        float vertical = 0f;


        if (Keyboard.current.aKey.isPressed)
        {
            horizontal = -1f;
        }

        if (Keyboard.current.dKey.isPressed)
        {
            horizontal = 1f;
        }

        if (Keyboard.current.sKey.isPressed)
        {
            vertical = -1f;
        }

        if (Keyboard.current.wKey.isPressed)
        {
            vertical = 1f;
        }


        // 第一人称移动方向
        // 是相对于 Player 当前朝向的
        _moveDirection =
            transform.right * horizontal
            +
            transform.forward * vertical;

        _moveDirection =
            Vector3.ClampMagnitude(
                _moveDirection,
                1f
            );
    }


    // 4. Mouse Look
    void LookAround()
    {
        Vector2 mouseDelta =
            Mouse.current.delta.ReadValue();

        float mouseX =
            mouseDelta.x * mouseSensitivity;

        float mouseY =
            mouseDelta.y * mouseSensitivity;

        transform.Rotate(
            Vector3.up * mouseX
        );

        _cameraRotationX -= mouseY;

        // 防止相机翻转
        _cameraRotationX =
            Mathf.Clamp(
                _cameraRotationX,
                -maxLookAngle,
                maxLookAngle
            );

        playerCamera.transform.localRotation =
            Quaternion.Euler(
                _cameraRotationX,
                0f,
                0f
            );
    }


    // 5. 移动 Player
    void MovePlayer()
    {
        Vector3 movement =
            _moveDirection * moveSpeed;

        movement.y =
            _verticalVelocity;

        controller.Move(
            movement * Time.deltaTime
        );
    }


    // 6. Gravity
    void ApplyGravity()
    {
        _verticalVelocity +=
            gravity * Time.deltaTime;
    }


    // 7. Jump
    void Jump()
    {
        if (
            Keyboard.current.spaceKey.wasPressedThisFrame
            &&
            controller.isGrounded
        )
        {
            _verticalVelocity =
                Mathf.Sqrt(
                    jumpHeight
                    *
                    -2f
                    *
                    gravity
                );
        }
    }



}