using UnityEngine;
using UnityEngine.InputSystem;

public delegate void WorldStateChange(float newWorldState); // avisarnos cada ves que cambie de estado world
public class WorldManager : MonoBehaviour
{
    public static WorldManager Instance { get; private set; } // más segura en la hora de ser llamar en los otros scripts

    public float worldState = 0f;
    public readonly float max_state = 3f;
    public readonly float min_state = -3f;
    public readonly float neutral_threshold = 0.5f;

    public event WorldStateChange OnWorldStateChanged; // para que los otros scripts se pueden suscribirse

    //Asegurar que en toda la escena solo hay un WorldManager
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // mantener el WorldManager cuando la escena se cambia
        }
    }

    // DISTOPIA = -1; NEUTRE = 0; UTOPIA = 1:
    public void ModifyWorldState(float deltaValue)
    {
        worldState += deltaValue;
        // limitar worldState = -1 ~ 1
        worldState = Mathf.Clamp(worldState, min_state, max_state);

        // avisar a todos los subscritos que el estado ha cambiado
        OnWorldStateChanged?.Invoke(worldState);
    }

    //Para que UI cosiga el texto
    public string GetCurrentWorldLabel()
    {
        if (worldState > neutral_threshold)
        {
            return "UTOPIA";
        }
        else if (worldState < -neutral_threshold)
        {
            return "DYSTOPIA";
        }
        else
        {
            return "NEUTRE";
        }
    }

    //Devuelve a UI el nivel de contaminación (estado del mundo) 
    public int GetPollutionLevel()
    {
        if (worldState > neutral_threshold)
        {
            return 1;
        }
        else if (worldState < -neutral_threshold)
        {
            return 3;
        }
        else
        {
            return 2;
        }
    }
}