using UnityEngine;

public class WorldObjectState : MonoBehaviour
{
    public GameObject neutralObj;
    public GameObject utopiaObj;
    public GameObject distopiaObj;

    public float thresholdUtopia = 1f;    // Cambiar state utopia
    public float thresholdDystopia = -1f; // Cambiar state distopia

    // Transition:
    // private float transitionDuration = 2f;

    private WorldManager worldManager;

    private void Start()
    {
        worldManager = WorldManager.Instance;

        if (worldManager == null)
        {
            Debug.LogError("WorldManager no existe en la escena: " + gameObject.name);
            return;
        }

        worldManager.OnWorldStateChanged += UpdateObjectState;

        // Aplicar el estado inicial
        UpdateObjectState(worldManager.WorldState);
    }

    private void OnDestroy()
    {
        if (worldManager != null)
        {
            worldManager.OnWorldStateChanged -= UpdateObjectState;
        }
    }
    //private void OnEnable()
    //{
    //    if (WorldManager.Instance != null)
    //    {
    //        WorldManager.Instance.OnWorldStateChanged += UpdateObjectState;
    //        UpdateObjectState(WorldManager.Instance.WorldState);
    //    }
    //}

    //private void OnDisable()
    //{
    //    if (WorldManager.Instance != null)
    //    {
    //        WorldManager.Instance.OnWorldStateChanged -= UpdateObjectState;
    //    }
    //}

    private void UpdateObjectState(float worldState)
    {
        Debug.Log(gameObject.name + " recibe WorldState: " + worldState);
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

    private void ApplyPositiveState()
    {
        if (neutralObj != null) neutralObj.SetActive(false); // neutralObj.SetActive(false);
        if (utopiaObj != null) utopiaObj.SetActive(true); // utopiaObj.SetActive(true);
        if (distopiaObj != null) distopiaObj.SetActive(false); // distopiaObj.SetActive(false);
    }

    private void ApplyNegativeState()
    {
        if (neutralObj != null) neutralObj.SetActive(false); // neutralObj.SetActive(false);
        if (utopiaObj != null) utopiaObj.SetActive(false); // utopiaObj.SetActive(false);
        if (distopiaObj != null) distopiaObj.SetActive(true); // distopiaObj.SetActive(true);
    }

    private void ApplyNeutralState()
    {
        if (neutralObj != null) neutralObj.SetActive(true); // neutralObj.SetActive(true);
        if (utopiaObj != null) utopiaObj.SetActive(false); // utopiaObj.SetActive(false);
        if (distopiaObj != null) distopiaObj.SetActive(false); // distopiaObj.SetActive(false);
    }
}