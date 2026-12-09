using UnityEngine;
using UnityEngine.InputSystem;

public delegate void WorldStateChange(float newWorldState); // avisarnos cada ves que cambie de estado world
public class WorldManager : MonoBehaviour
{
    public static WorldManager Instance { get; private set; } // más segura en la hora de ser llamar en los otros scripts

    public float worldState = 0f;

    public event WorldStateChange OnWorldStateChanged; // para que los otros scripts se pueden suscribirse

    //Asegurar que en toda la escena solo hay un WorldManager
    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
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
        worldState = Mathf.Clamp(worldState, -1f, 1f);

        // avisar a todos los subscritos que el estado ha cambiado
        OnWorldStateChanged?.Invoke(worldState);
    }
}
