using UnityEngine;

public class MantaState : MonoBehaviour
{
    public GameObject MantaNormal;
    public GameObject MantaBad;

    private void Start()
    {
        ChangeManta(WorldManager.Instance.worldState);

        WorldManager.Instance.OnWorldStateChanged += ChangeManta;
    }

    private void OnDestroy()
    {
        if (WorldManager.Instance != null)
        {
            WorldManager.Instance.OnWorldStateChanged -= ChangeManta;
        }
    }

    public void ChangeManta(float newWorldState)
    {
        if (newWorldState <= -0.99f)
        {
            MantaNormal.SetActive(false);
            MantaBad.SetActive(true);
        }
        else
        {
            MantaNormal.SetActive(true);
            MantaBad.SetActive(false);
        }
    }
}

