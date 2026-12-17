using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    // Importar script school fish
    private SchoolOfFish nearbyFish;
    public SchoolOfFish currentFishGroup;

    // Bloquear el movimiento del jugador
    public bool blockPlayerMovement { get; private set; }

    private PlayerInput playerInput;

    void Awake()
    {
        playerInput = GetComponent<PlayerInput>();

        if (playerInput == null)
            Debug.LogError("PlayerInput component is missing!");
    }

    // F para iniciar interaccion con el banco de pez
    public void OnInteract(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;
        if (blockPlayerMovement) return;
        if (nearbyFish == null) return;

        OpenInteractionDialog(nearbyFish);
    }

    // El jugador entra en el rango de los peces
    public void OnFishEntered(SchoolOfFish fish)
    {
        nearbyFish = fish;

        if (!blockPlayerMovement && UIManager.Instance != null)
        {
            UIManager.Instance.ShowWarning("[F] Interact");
        }
    }

    // El jugador sale del rango
    public void OnFishExited(SchoolOfFish fish)
    {
        if (nearbyFish == fish)
            nearbyFish = null;

        if (currentFishGroup == fish)
            CloseInteractionDialog();

        if (nearbyFish == null && UIManager.Instance != null)
        {
            UIManager.Instance.ClearWarning();
        }
    }

    // Abrir el panel de decisión
    private void OpenInteractionDialog(SchoolOfFish fishGroup)
    {
        if (fishGroup == null || playerInput == null)
            return;

        currentFishGroup = fishGroup;
        blockPlayerMovement = true;

        // Ocultar el aviso de proximidad
        UIManager.Instance.ClearWarning();

        // Cambiar el Action Map
        playerInput.SwitchCurrentActionMap("UI");

        // Mostrar panel
        UIManager.Instance.ShowInteractionPanel(true);

        // Mostrar cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // Cerrar InteractionPanel cuando el jugador acabe de decidir
    private void MakeDecision(float amount, bool disturb)
    {
        if (currentFishGroup == null)
            return;

        WorldManager.Instance.ModifyWorldState(amount);

        currentFishGroup.FinishFishInteraction();

        CloseInteractionDialog();
    }

    // Q: SÍ, perturbar
    public void OnSelectYes(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;
        if (currentFishGroup == null) return;

        WorldManager.Instance.ModifyWorldState(-0.5f);

        // Desaparecer peces y mostrar burbujas
        currentFishGroup.FinishFishInteraction();

        CloseInteractionDialog();
    }

    // E: NO, respetar
    public void OnSelectNo(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;
        if (currentFishGroup == null) return;

        WorldManager.Instance.ModifyWorldState(0.5f);

        // Desaparecer peces y mostrar burbujas
        currentFishGroup.FinishFishInteraction();

        CloseInteractionDialog();
    }

    // Cerrar panel y volver a explorar
    private void CloseInteractionDialog()
    {
        currentFishGroup = null;
        blockPlayerMovement = false;

        if (playerInput != null)
            playerInput.SwitchCurrentActionMap("Player");

        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowInteractionPanel(false);

            if (nearbyFish != null)
                UIManager.Instance.ShowWarning("[F] Interact");
            else
                UIManager.Instance.ClearWarning();
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Cancelación por si el jugador abandona el rango
    public void CancelInteraction()
    {
        if (currentFishGroup != null)
            CloseInteractionDialog();
    }
}