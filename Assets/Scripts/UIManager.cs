using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    // InstructionPanel
    [SerializeField] private GameObject instructionPanel;
    [SerializeField] private Button AgreeButton;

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
    }

    private void Start()
    {
        // Initial UI configuration
        ShowInteractionPanel(false);
        ClearWarning();

        if (instructionPanel != null)
            instructionPanel.SetActive(true);

        if (AgreeButton != null)
            AgreeButton.onClick.AddListener(AcceptInstructions);

        if (WorldManager.Instance != null)
            UpdateWorldUI(WorldManager.Instance.WorldState);
    }

    // Instructions
    public void AcceptInstructions()
    {
        if (instructionPanel != null)
            instructionPanel.SetActive(false);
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

    // World information
    public void UpdateWorldUI(float state)
    {
        if (worldStateText != null)
            worldStateText.text = "World State: " + state.ToString("F1");

        if (pollutionText != null)
            pollutionText.text = "Pollution: " + CalculatePollution(state).ToString("F0") + "%";
    }

    private float CalculatePollution(float state)
    {
        // Maps worldState [-3, 3] to pollution [100, 0].
        return Mathf.InverseLerp(3f, -3f, state) * 100f;
    }
}