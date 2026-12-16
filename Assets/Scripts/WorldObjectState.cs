using UnityEngine;

public class WorldObjectState : MonoBehaviour
{
    public GameObject neutralObj;
    public GameObject utopiaObj;
    public GameObject distopiaObj;

    public float thresholdUtopia = 1f;    // Cambiar state utopia
    public float thresholdDystopia = -1f; // Cambiar state distopia

    // Transition:
    private float transitionDuration = 2f;

    private void OnEnable()
    {
        if (WorldManager.Instance != null)
        {
            WorldManager.Instance.OnWorldStateChanged += UpdateObjectState;
            UpdateObjectState(WorldManager.Instance.WorldState);
        }
    }

    private void OnDisable()
    {
        if (WorldManager.Instance != null)
        {
            WorldManager.Instance.OnWorldStateChanged -= UpdateObjectState;
        }
    }

    private void UpdateObjectState(float worldState)
    {
        if (worldState >= thresholdUtopia)
        {
            ApplyPositiveState();
        }
        else if (worldState <= thresholdDystopia)
        {
            ApplyNegativeState();
        }
        else
        {
            ApplyNeutralState();
        }
    }

    protected virtual void ApplyPositiveState()
    {
        neutralObj.SetActive(false);
        utopiaObj.SetActive(true);
        distopiaObj.SetActive(false);
    }

    protected virtual void ApplyNegativeState()
    {
        neutralObj.SetActive(false);
        utopiaObj.SetActive(false);
        distopiaObj.SetActive(true);
    }

    protected virtual void ApplyNeutralState()
    {
        neutralObj.SetActive(true);
        utopiaObj.SetActive(false);
        distopiaObj.SetActive(false);
    }
}