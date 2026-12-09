using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerScript : MonoBehaviour
{
    // Parametros Natacion:
    public float swimSpeed = 11f;
    public float upDownSpeed = 4f;
    public float lookSensitivity = 0.08f;
    public float gravity = -0.5f;

    // Referencia Camara:
    public Transform followCam;

    // Referencia Animacion:
    public Animator anim;

    // Referencia Movimiento:
    private CharacterController controller;
    private Vector2 moveInput;
    private Vector2 lookInput;
    private bool swimUp;
    private bool swimDown;

    // Referencia Visualizacion:
    private float pitch;
    private float yaw;
    private const float pitchClamMin = -30f; // Min Vertical
    private const float pitchClampMax = 70f; // Max Vertical
    private const float yawClamMin = -80f; // Min Horizontal
    private const float yawClamMax = 80f; // Max Horizontal

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        yaw = 0f; // Configurar que al inicial la camara se situa detras del Player
        pitch = followCam.localEulerAngles.x;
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
        // Para que la camara gire independientemente
        yaw -= lookInput.x * lookSensitivity;
        pitch += lookInput.y * lookSensitivity;


        // Limitar los angulos hor y ver
        yaw = Mathf.Clamp(yaw, yawClamMin, yawClamMax);
        pitch = Mathf.Clamp(pitch, pitchClamMin, pitchClampMax);

        followCam.localRotation = Quaternion.Euler(pitch, yaw, 0);

        Vector3 moveDir = transform.right * moveInput.x + transform.forward * moveInput.y;
        moveDir *= swimSpeed;

        if (swimUp) moveDir.y += upDownSpeed;
        if (swimDown) moveDir.y -= upDownSpeed;

        moveDir.y += gravity * Time.deltaTime;

        controller.Move(moveDir * Time.deltaTime);

        anim.SetBool("IsSwimming", moveInput.magnitude > 0.1f);
    }
}