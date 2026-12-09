using UnityEngine;

public class SharkState : MonoBehaviour
{
    public GameObject SharkNormal;
    public GameObject SharkBad;

    private void Start()
    {
        ChangeShark(WorldManager.Instance.worldState);

        WorldManager.Instance.OnWorldStateChanged += ChangeShark;
    }

    private void OnDestroy()
    {
        if (WorldManager.Instance != null)
        {
            WorldManager.Instance.OnWorldStateChanged -= ChangeShark;
        }
    }

    public void ChangeShark(float newWorldState)
    {
        if (newWorldState <= -0.99f)
        {
            SharkNormal.SetActive(false);
            SharkBad.SetActive(true);
        }
        else
        {
            SharkNormal.SetActive(true);
            SharkBad.SetActive(false);
        }
    }
}

