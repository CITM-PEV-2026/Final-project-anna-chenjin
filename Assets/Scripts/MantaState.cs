using UnityEngine;

public class MantaState : MonoBehaviour
{
    public GameObject neutralObj;
    public GameObject utopiaObj;
    public GameObject distopiaObj;

    public float thresholdUtopia = 1f;    // Cambiar state
    public float thresholdDistopia = -1f; // Cambiar state

    private void Start()
    {
        UpdateCreatureVisual(WorldManager.Instance.worldState);
        WorldManager.Instance.OnWorldStateChanged += UpdateCreatureVisual;
    }

    private void OnDestroy()
    {
        if (WorldManager.Instance != null)
        {
            WorldManager.Instance.OnWorldStateChanged -= UpdateCreatureVisual;
        }
    }

    private void UpdateCreatureVisual(float state)
    {
        // tancar
        neutralObj?.SetActive(false);
        utopiaObj?.SetActive(false);
        distopiaObj?.SetActive(false);

        if (state >= thresholdUtopia)
        {
            utopiaObj?.SetActive(true);
        }
        else if (state <= thresholdDistopia)
        {
            distopiaObj?.SetActive(true);
        }
        else
        {
            neutralObj?.SetActive(true);
        }
    }
}

