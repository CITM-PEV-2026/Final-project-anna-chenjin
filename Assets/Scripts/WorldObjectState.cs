using UnityEngine;

public class WorldObjectState : MonoBehaviour
{
    public GameObject Good;
    public GameObject Bad;

    public float thresholdDystopia = -0.5f;

    private WorldManager worldManager;

    private void Start()
    {
        worldManager = WorldManager.Instance;

        if (worldManager == null)
        {
            Debug.LogError("WorldManager no existe en la escena: " + gameObject.name);
            return;
        }

        // Escuchar los cambios del mundo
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

        if (worldState <= thresholdDystopia)
        {
            // Mundo distopico: mostrar octopus malo
            Good.SetActive(false);
            Bad.SetActive(true);
        }
        else
        {
            // Mundo neutral o utopico: mostrar octopus bueno
            Good.SetActive(true);
            Bad.SetActive(false);
        }
    }
}
