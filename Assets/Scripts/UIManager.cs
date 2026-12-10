using UnityEngine;
using TMPro; // Necesario para TextMeshPro

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Panel de Instrucciones")]
    public GameObject instructionsPanel;

    [Header("Panel pregunta peces")]
    public GameObject FishQuestionPanel;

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

        // Al inicial la ventana de interacion esta ocultada
        if (FishQuestionPanel != null)
            FishQuestionPanel.SetActive(false);

        // Valores iniciales por defecto
        UpdateWorldStateUI("Neutral");
        UpdatePollutionLevel(1);
        ClearWarning();

        WorldManager.Instance.OnWorldStateChanged += RefreshHudByWorldValue;
    }

    private void OnEnable()
    {
        if (WorldManager.Instance != null)
        {
            WorldManager.Instance.OnWorldStateChanged += HandleWorldStateChanged;
        }
    }

    private void OnDisable()
    {
        if (WorldManager.Instance != null)
        {
            WorldManager.Instance.OnWorldStateChanged -= HandleWorldStateChanged;
        }
    }

    // Este método se ejecuta automáticamente cada vez que cambia worldState (-1 a 1)
    private void HandleWorldStateChanged(float newWorldState)
    {
        if (newWorldState <= -0.3f)
        {
            UpdateWorldStateUI("Dystopian");
            UpdatePollutionLevel(3);
        }
        else if (newWorldState >= 0.3f)
        {
            UpdateWorldStateUI("Utopian");
            UpdatePollutionLevel(1);
        }
        else
        {
            UpdateWorldStateUI("Neutral");
            UpdatePollutionLevel(2);
        }
    }

    // Esta función se asignará al botón "I Agree"
    public void OnAgreeButtonClicked()
    {
        instructionsPanel.SetActive(false); // Oculta la tarjeta
        Time.timeScale = 1f;                // Reanuda/empieza el juego

        // Bloqueamos el ratón para controlar la cámara del jugador al nadar
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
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

    public void ShowFishQuestionPanel(bool visible)
    {
        if (FishQuestionPanel != null)
        {
            FishQuestionPanel.SetActive(visible);
        }
    }
    void RefreshHudByWorldValue(float worldValue)
    {
        // worldValue: -1 Distopia | 0 Neutre | +1 Utopia
        if (worldValue > 0.35f)
        {
            UpdateWorldStateUI("Utopian");
            UpdatePollutionLevel(1);
        }
        else if (worldValue < -0.35f)
        {
            UpdateWorldStateUI("Dystopian");
            UpdatePollutionLevel(3);
        } 
        else
        {
            UpdateWorldStateUI("Neutral");
            UpdatePollutionLevel(2);
        }
    }

    private void OnDestroy()
    {
        // Dejar de suscribir para evitar fugas de memoria
        if (WorldManager.Instance != null)
        {
            WorldManager.Instance.OnWorldStateChanged -= RefreshHudByWorldValue;
        }
    }
}