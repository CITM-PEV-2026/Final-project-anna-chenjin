using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    // Importar script school fish
    public SchoolOfFish currentFishGroup;

    // Bloquear el movimiento del jugador
    public bool blockPlayerMovement = false;

    private PlayerInput _playerInput;

    void Awake()
    {
        _playerInput = GetComponent<PlayerInput>();
    }

    // Q como Yes, worldState +=0.5
    public void OnSelectYes(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;
        if (currentFishGroup == null) return;

        // Modificar worldstate
        WorldManager.Instance.ModifyWorldState(0.5f);

        currentFishGroup.DisturbFish();
        CloseInteractionDialog();
    }

    // E como No, worldState -=0.5
    public void OnSelectNo(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;
        if (currentFishGroup == null) return;

        // Modificar worldstate
        WorldManager.Instance.ModifyWorldState(-0.5f);

        currentFishGroup.RespectFish();
        CloseInteractionDialog();
    }

    // Abrir la ventana UI
    public void OpenInteractionDialog(SchoolOfFish fishGroup)
    {
        currentFishGroup = fishGroup;
        blockPlayerMovement = true;
        // Cambiar al UI, solo permite Q/E
        _playerInput.SwitchCurrentActionMap("UI");

        // Oculta el texto de aviso superior al abrir el panel central
        UIManager.Instance.ClearWarning();
        // Llamar al UIManager
        UIManager.Instance.ShowFishQuestionPanel(true);

        // Mostrar Cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

    }

    // Cuando el jugador acaba de decidir puede seguir moviendo
    public void CloseInteractionDialog()
    {
        currentFishGroup = null;
        blockPlayerMovement = false;
        // Volver al Player Map para poder seguir nadando
        _playerInput.SwitchCurrentActionMap("Player");

        UIManager.Instance.ShowFishQuestionPanel(false);

        // Esconder Cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Si el jugador se va de la zona interacion deja de poder interactuar con los peces
    public void CancelInteraction()
    {
        if (blockPlayerMovement)
        {
            CloseInteractionDialog();
        }
    }

    // Llamar cuando el jugador se acerca a los peces (antes de tocarlos)
    public void OnFishApproached()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowWarning("Look! There are some fish, let's go play with them!");
        }
    }

    // Llamar cuando el jugador se aleja de los peces
    public void OnFishLeft()
    {
        CancelInteraction();
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ClearWarning();
        }
    }
}