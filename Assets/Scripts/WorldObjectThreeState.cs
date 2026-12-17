using UnityEngine;

public class WorldObjectThreeState : MonoBehaviour
{
    public GameObject neutralObj;
    public GameObject utopiaObj;
    public GameObject distopiaObj;

    public float thresholdUtopia = 1f;    // Cambiar state utopia
    public float thresholdDystopia = -1f; // Cambiar state distopia

    // Transition: (no esta funcionando)
    //private float transitionDuration = 2f;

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

    private void UpdateObjectState(float worldState)
    {
        Debug.Log(gameObject.name + " recibe WorldState: " + worldState);
        if (worldState >= thresholdUtopia)
        {
            // Estado utopico
            neutralObj.SetActive(false);
            utopiaObj.SetActive(true);
            distopiaObj.SetActive(false);
        }
        else if (worldState <= thresholdDystopia)
        {
            // Estado distopico
            neutralObj.SetActive(false);
            utopiaObj.SetActive(false);
            distopiaObj.SetActive(true);
        }
        else
        {
            // Estado neutral
            neutralObj.SetActive(true);
            utopiaObj.SetActive(false);
            distopiaObj.SetActive(false);
        }
    }
}
