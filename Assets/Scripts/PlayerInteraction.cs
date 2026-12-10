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

    // Q como Yes
    public void OnSelectYes(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;
        if (currentFishGroup == null) return;

        // Ejecutar la logica de interrupcion
        currentFishGroup.DisturbFish();
        CloseInteractionDialog();
    }

    // E como No
    public void OnSelectNo(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;
        if (currentFishGroup == null) return;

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

        // Llamar al UIManager
        UIManager.Instance.ShowFishQuestionPanel(true);
    }

    // Cuando el jugador acaba de decidir puede seguir moviendo
    public void CloseInteractionDialog()
    {
        currentFishGroup = null;
        blockPlayerMovement = false;
        // Volver al Player Map para poder seguir nadando
        _playerInput.SwitchCurrentActionMap("Player");

        UIManager.Instance.ShowFishQuestionPanel(false);
    }

    // Si el jugador se va de la zona interacion deja de poder interactuar con los peces
    public void CancelInteraction()
    {
        if (blockPlayerMovement)
        {
            CloseInteractionDialog();
        }
    }
}
