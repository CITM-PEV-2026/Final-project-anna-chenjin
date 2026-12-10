using UnityEngine;

public class SchoolOfFish : MonoBehaviour
{
    // Nodo raiz del modelo school fish
    public Transform fishRoot;
    // Autorellenar con todos los peces pequeños
    public Transform[] allFishes;

    // Parametros de dispersion
    public float scatterForce = 6f;
    public float scatterDuration = 2.8f;

    private bool isScattered = false;
    private float scatterTimer;
    private Vector3[] originalLocalPositions;
    private Rigidbody[] fishRbs;

    void Awake()
    {
        // Coger a todo los peces
        if ((allFishes == null || allFishes.Length == 0) && fishRoot != null)
        {
            allFishes = fishRoot.GetComponentsInChildren<Transform>(includeInactive: false);
        }

        originalLocalPositions = new Vector3[allFishes.Length];
        fishRbs = new Rigidbody[allFishes.Length];

        for (int i = 0; i < allFishes.Length; i++)
        {
            originalLocalPositions[i] = allFishes[i].localPosition;
            fishRbs[i] = allFishes[i].GetComponent<Rigidbody>();
            if (fishRbs[i] == null)
            {
                fishRbs[i] = allFishes[i].gameObject.AddComponent<Rigidbody>();
            }
            fishRbs[i].useGravity = false;
        }
    }

    void Update()
    {
        if (isScattered)
        {
            scatterTimer -= Time.deltaTime;
            if (scatterTimer <= 0)
            {
                ResetFishPosition();
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("When a player enters the trigger area for a school of fish, they can interact with it.");
            PlayerInteraction playerInteraction = other.GetComponent<PlayerInteraction>();
            if (playerInteraction != null)
            {
                playerInteraction.OpenInteractionDialog(this);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("The player leaves the school of fish.");
            PlayerInteraction playerInteraction = other.GetComponent<PlayerInteraction>();
            if (playerInteraction != null)
            {
                playerInteraction.CancelInteraction();
            }
        }
    }

    // Si decide molestar, los peces se separan y se modifica el parametro de world -
    public void DisturbFish()
    {
        if (isScattered) return;

        isScattered = true;
        scatterTimer = scatterDuration;

        for (int i = 0; i < allFishes.Length; i++)
        {
            Vector3 randomDir = Random.insideUnitSphere;
            randomDir.y *= 0.3f;
            fishRbs[i].AddForce(randomDir * scatterForce, ForceMode.Impulse);
        }

        // Modificar el estado de mundo
        WorldManager.Instance.ModifyWorldState(-0.4f);
    }

    // Si decide no molestar, los peces no se separan y se modifica el parametro de world +
    public void RespectFish()
    {
        Debug.Log("Choosing not to disturb the school of fish\"");
        WorldManager.Instance.ModifyWorldState(0.3f);
    }

    void ResetFishPosition()
    {
        isScattered = false;
        for (int i = 0; i < allFishes.Length; i++)
        {
            allFishes[i].localPosition = originalLocalPositions[i];
            allFishes[i].localRotation = Quaternion.identity;
            fishRbs[i].linearVelocity = Vector3.zero;
        }
    }
}
