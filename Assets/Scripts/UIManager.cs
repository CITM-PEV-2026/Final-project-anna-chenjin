using UnityEngine;
using TMPro; // Necesario para TextMeshPro

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Panel de Instrucciones")]
    public GameObject instructionsPanel;

    [Header("Textos del HUD (en inglés)")]
    public TextMeshProUGUI worldStateText;   // Izquierda: Utopian, Neutral, Dystopian
    public TextMeshProUGUI warningText;      // Centro: Avisos al jugador
    public TextMeshProUGUI pollutionText;    // Derecha: Nivel 1 a 3

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        // Liberamos y mostramos el ratón para poder clicar el botón
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Al empezar, mostramos las instrucciones y pausamos el juego
        instructionsPanel.SetActive(true);
        Time.timeScale = 0f;

        // Valores iniciales por defecto
        UpdateWorldStateUI("Neutral");
        UpdatePollutionLevel(1);
        ClearWarning();
    }

    // Esta función se asignará al botón "I Agree"
    public void OnAgreeButtonClicked()
    {
        instructionsPanel.SetActive(false); // Oculta la tarjeta
        Time.timeScale = 1f;                // Reanuda/empieza el juego
    }

    // Actualiza el texto de la izquierda (Utopian / Neutral / Dystopian)
    public void UpdateWorldStateUI(string stateName)
    {
        worldStateText.text = $"World State: {stateName}";
    }

    // Actualiza el texto de la derecha (Nivel 1 a 3)
    public void UpdatePollutionLevel(int level)
    {
        level = Mathf.Clamp(level, 1, 3); // Asegura que siempre esté entre 1 y 3
        pollutionText.text = $"Pollution Level: {level} / 3";
    }

    // Muestra un aviso en el centro superior
    public void ShowWarning(string message)
    {
        warningText.text = message;
    }

    // Limpia el aviso del centro
    public void ClearWarning()
    {
        warningText.text = "";
    }
}