using UnityEngine;

public class OctopusState : MonoBehaviour
{
    public GameObject OctopusNormal;
    public GameObject OctopusBad;

    private void Start()
    {
        ChangeOctopus(WorldManager.Instance.worldState);

        WorldManager.Instance.OnWorldStateChanged += ChangeOctopus;
    }

    private void OnDestroy()
    {
        if (WorldManager.Instance != null)
        {
            WorldManager.Instance.OnWorldStateChanged -= ChangeOctopus;
        }
    }

    public void ChangeOctopus(float newWorldState)
    {
        if (newWorldState <= -0.99f)
        {
            OctopusNormal.SetActive(false);
            OctopusBad.SetActive(true);
        }
        else
        {
            OctopusNormal.SetActive(true);
            OctopusBad.SetActive(false);
        }
    }
}
