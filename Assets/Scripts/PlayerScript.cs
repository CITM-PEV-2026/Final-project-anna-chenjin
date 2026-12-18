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
    public float rotationSpeed = 720f;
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
    private const float yawClamMin = -20f; // Min Horizontal
    private const float yawClamMax = 20f; // Max Horizontal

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
        Debug.Log("down "+ swimDown);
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




            Vector3 movementDirection = new Vector3(moveInput.x, 0f, moveInput.y);
            movementDirection = Quaternion.AngleAxis(followCam.rotation.eulerAngles.y, Vector3.up) * movementDirection;
            movementDirection.Normalize();



            //Vector3 moveDir = transform.right * moveInput.x + transform.forward * moveInput.y;

            movementDirection *= swimSpeed;

            if (swimUp) movementDirection.y += upDownSpeed;
            if (swimDown) movementDirection.y -= upDownSpeed;

            Debug.Log("movement y "+ movementDirection.y+", updown "+ upDownSpeed);
            

            // Funcion para evitar recorte de jugador con el suelo
            if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, minDistanceToGround))
            {
                if (hit.collider.CompareTag("Ground"))
                {
                    // Si toca el suelo deja de bajar
                    if (movementDirection.y < 0)
                    {
                        movementDirection.y = 0;
                    }
                }
            }
            Debug.DrawRay(transform.position, Vector3.down * minDistanceToGround, Color.red);
            //Aplicar movimiento al Player:
            controller.Move(movementDirection * Time.deltaTime);
            //Animacion:
            anim.SetBool("IsSwimming", moveInput.magnitude > 0.1f);
        }

    }
}