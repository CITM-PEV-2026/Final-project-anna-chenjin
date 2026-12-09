using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerScript : MonoBehaviour
{
    public float swimSpeed = 8f;
    public float upDownSpeed = 3f;
    public float lookSensitivity = 0.2f;
    public float gravity = -0.5f;

    public Animator anim;

    private CharacterController controller;
    private Vector2 moveInput;
    private Vector2 lookInput;
    private bool swimUp;
    private bool swimDown;
    private float pitch;
    private float yaw;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        yaw = transform.eulerAngles.y;
    }

    public void OnMove(InputAction.CallbackContext ctx)
    {
        if (ctx.performed || ctx.started)
        {
            moveInput = ctx.ReadValue<Vector2>();
        }
        else if (ctx.canceled)
        {
            moveInput = Vector2.zero;
        }
    }

    public void OnLook(InputAction.CallbackContext ctx)
    {
        lookInput = ctx.ReadValue<Vector2>();
    }

    public void OnSwimUp(InputAction.CallbackContext ctx)
    {
        swimUp = ctx.performed;
    }

    public void OnSwimDown(InputAction.CallbackContext ctx)
    {
        swimDown = ctx.performed;
    }

    void Update()
    {
        yaw += lookInput.x * lookSensitivity;
        pitch -= lookInput.y * lookSensitivity;
        pitch = Mathf.Clamp(pitch, -80f, 80f);
        transform.rotation = Quaternion.Euler(pitch, yaw, 0);

        Vector3 moveDir = transform.right * moveInput.x + transform.forward * moveInput.y;
        moveDir *= swimSpeed;

        if (swimUp) moveDir.y += upDownSpeed;
        if (swimDown) moveDir.y -= upDownSpeed;

        moveDir.y += gravity * Time.deltaTime;
        controller.Move(moveDir * Time.deltaTime);

        anim.SetBool("IsSwimming", moveInput.magnitude > 0.1f);
    }
}