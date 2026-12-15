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

        // Inicial HUD
        RefreshAllWorldUI();
        ClearWarning();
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

    private void HandleWorldStateChanged(float newWorldState)
    {
        RefreshAllWorldUI();
    }

    private void RefreshAllWorldUI()
    {
        if (WorldManager.Instance == null) return;

        string label = WorldManager.Instance.GetCurrentWorldLabel();
        int pollutionLvl = WorldManager.Instance.GetPollutionLevel();

        UpdateWorldStateUI(label);
        UpdatePollutionLevel(pollutionLvl);
    }

    // Esta función se asignará al botón "I Agree"
    public void OnAgreeButtonClicked()
    {
        instructionsPanel.SetActive(false);
        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void UpdateWorldStateUI(string stateName)
    {
        worldStateText.text = $"World State: {stateName}";
    }

    public void UpdatePollutionLevel(int level)
    {
        level = Mathf.Clamp(level, 1, 3);
        pollutionText.text = $"Pollution Level: {level} / 3";
    }

    public void ShowWarning(string message)
    {
        warningText.text = message;
    }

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

    private void OnDestroy()
    {
        if (WorldManager.Instance != null)
        {
            WorldManager.Instance.OnWorldStateChanged -= HandleWorldStateChanged;
        }
    }
}