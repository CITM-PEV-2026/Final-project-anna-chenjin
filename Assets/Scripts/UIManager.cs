using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    // InstructionPanel
    [SerializeField] private GameObject instructionPanel;
    [SerializeField] private Button AgreeButton;
    //Empieza el scenario cuando el jugador acepta las instrucciones
    public bool GameStarted { get; private set; } = false;
    // World UI:
    [SerializeField] private TMP_Text worldStateText;
    [SerializeField] private TMP_Text warningText;
    [SerializeField] private TMP_Text pollutionText;

    // InteractionPanel
    [SerializeField] private GameObject interactionPanel;
    [SerializeField] private TMP_Text questionText;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        GameStarted = false;

        if (instructionPanel != null)
            instructionPanel.SetActive(true);

        if (interactionPanel != null)
            interactionPanel.SetActive(false);

        if (warningText != null)
            warningText.gameObject.SetActive(false);

        // Cursor visible para pulsar Agree
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    private void OnEnable()
    {
        if (AgreeButton != null)
            AgreeButton.onClick.AddListener(AcceptInstructions);

        if (WorldManager.Instance != null)
            WorldManager.Instance.OnWorldStateChanged += UpdateWorldUI;
    }

    private void Start()
    {
        if (AgreeButton == null)
            Debug.LogError("UIManager: Agree Button is not assigned!");

        if (WorldManager.Instance != null)
            UpdateWorldUI(WorldManager.Instance.WorldState);
    }

    private void OnDisable()
    {
        if (AgreeButton != null)
            AgreeButton.onClick.RemoveListener(AcceptInstructions);

        if (WorldManager.Instance != null)
            WorldManager.Instance.OnWorldStateChanged -= UpdateWorldUI;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    // Instructions
    public void AcceptInstructions()
    {
        //if (instructionPanel != null)
        //    instructionPanel.SetActive(false);
        if (GameStarted)
            return;

        GameStarted = true;

        if (instructionPanel != null)
            instructionPanel.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Debug.Log("Game Started!");
    }

    // Warning
    public void ShowWarning(string message)
    {
        if (warningText == null) return;

        warningText.text = message;
        warningText.gameObject.SetActive(true);
    }

    public void ClearWarning()
    {
        if (warningText != null)
            warningText.gameObject.SetActive(false);
    }

    // Interaction
    public void ShowInteractionPanel(bool show)
    {
        if (interactionPanel != null)
            interactionPanel.SetActive(show);
    }

    public void SetQuestion(string question)
    {
        if (questionText != null)
            questionText.text = question;
    }

    public void UpdateWorldUI(float state)
    {
        if (worldStateText != null)
        {
            if (state > WorldManager.WorldThreshold)
                worldStateText.text = "World State: UTOPIA";

            else if (state < -WorldManager.WorldThreshold)
                worldStateText.text = "World State: DYSTOPIA";

            else
                worldStateText.text = "World State: NEUTRAL";
        }

        if (pollutionText != null)
        {
            float pollution = Mathf.InverseLerp(3f, -3f, state) * 100f;

            pollutionText.text = "Pollution: " +
                pollution.ToString("F0") + "%";
        }
    }
}