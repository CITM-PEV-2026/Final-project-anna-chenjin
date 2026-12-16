using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class WorldManager : MonoBehaviour
{
    public static WorldManager Instance { get; private set; } // más segura en la hora de ser llamar en los otros scripts

    private float worldState = 0f;
    public float WorldState => worldState;

    public const float MaxState = 3f;
    public const float MinState = -3f;
    public const float NeutralThreshold = 0.5f;
    public const float WorldThreshold = 1f;

    public event Action<float> OnWorldStateChanged;// para que los otros scripts se pueden suscribirse

    public enum WorldType
    {
        Dystopia,
        Neutral,
        Utopia
    }

    public WorldType CurrentWorldType
    {
        get
        {
            if (worldState > WorldThreshold)
                return WorldType.Utopia;

            if (worldState < -WorldThreshold)
                return WorldType.Dystopia;

            return WorldType.Neutral;
        }
    }

    //Asegurar que en toda la escena solo hay un WorldManager
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    // DISTOPIA = -1; NEUTRE = 0; UTOPIA = 1:
    public void ModifyWorldState(float amount)
    {
        float newState = Mathf.Clamp(
            worldState + amount,
            MinState,
            MaxState
        );

        if (Mathf.Approximately(newState, worldState))
            return;

        worldState = newState;

        OnWorldStateChanged?.Invoke(worldState);

        worldState = Mathf.Clamp(worldState + amount, -3f, 3f);

        OnWorldStateChanged?.Invoke(worldState);

        if (UIManager.Instance != null)
            UIManager.Instance.UpdateWorldUI(worldState);
    }

    //Devuelve a UI el nivel de contaminación (estado del mundo) 
    public int GetPollutionLevel()
    {
        if (worldState > WorldThreshold)
        {
            return 1;
        }
        else if (worldState < -WorldThreshold)
        {
            return 3;
        }
        return 2;
    }
    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}