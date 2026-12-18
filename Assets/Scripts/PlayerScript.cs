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
    public float minDistanceToGround = 0.6f; // Distancia minima para no atrevesar el suelo

    // Referencia PlayerActionmap:
    public PlayerInteraction playerInteraction;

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
        // Dejamos el ratón libre al empezar para poder pulsar I Agree
        Cursor.lockState = CursorLockMode.None;
        yaw = 0f; // Configurar que al inicial la camara se situa detras del Player
        //pitch = followCam.localEulerAngles.x;
        pitch = 0f;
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
        // El juego no empieza hasta pulsar Agree
        if (UIManager.Instance == null ||
            !UIManager.Instance.GameStarted)
        {
            moveInput = Vector2.zero;
            lookInput = Vector2.zero;
            swimUp = false;
            swimDown = false;

            return;
        }

        // Bloquear movimiento durante la interacción
        if (playerInteraction != null &&
            playerInteraction.blockPlayerMovement)
        {
            moveInput = Vector2.zero;
            swimUp = false;
            swimDown = false;

            if (anim != null)
                anim.SetBool("IsSwimming", false);

            return;
        }

        // Si el juego está pausado (panel de instrucciones abierto), no hacer nada
        if (Time.timeScale == 0f) return;

        // Bloquear move Player:
        if (playerInteraction != null && playerInteraction.blockPlayerMovement)
        {
            moveInput = Vector2.zero;
            swimUp = false;
            swimDown = false;

            anim.SetBool("IsSwimming", false);
            return;
        }

        // Para que la camara gire independientemente
        yaw -= lookInput.x * lookSensitivity;
        pitch += lookInput.y * lookSensitivity;

        // Limitar los angulos hor y ver
        yaw = Mathf.Clamp(yaw, yawClamMin, yawClamMax);
        pitch = Mathf.Clamp(pitch, pitchClamMin, pitchClampMax);

        followCam.localRotation = Quaternion.Euler(pitch, yaw, 0);

        if (moveInput != Vector2.zero)
        {
            float targetAngle = Mathf.Atan2(moveInput.x, moveInput.z) * Mathf.Rad2Deg + cameraTransform.eulerAngles.y;
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnVelocity, turnSpeed * Time.deltaTime);
            transform.rotation = Quaternion.Euler(0f, angle, 0f);
            Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
        
        

            //Vector3 moveDir = transform.right * moveInput.x + transform.forward * moveInput.y;

            moveDir *= swimSpeed;

            if (swimUp) moveDir.y += upDownSpeed;
            if (swimDown) moveDir.y -= upDownSpeed;

            // Funcion para evitar recorte de jugador co el suelo
            if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, minDistanceToGround))
            {
                if (hit.collider.CompareTag("Ground"))
                {
                    // Si toca el suelo deja de bajar
                    if (moveDir.y < 0)
                    {
                        moveDir.y = 0;
                    }
                }
            }
            Debug.DrawRay(transform.position, Vector3.down * minDistanceToGround, Color.red);
            //Aplicar movimiento al Player:
            controller.Move(moveDir * Time.deltaTime);
            //Animacion:
        anim.SetBool("IsSwimming", moveInput.magnitude > 0.1f);
        }

    }
}