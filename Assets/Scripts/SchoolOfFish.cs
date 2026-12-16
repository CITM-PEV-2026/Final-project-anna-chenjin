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
    public float maxScatterSpeed = 7f; // Limite velocidad para que no salgan disparados

    private bool isScattered = false;
    private float scatterTimer;
    private Vector3[] originalLocalPositions;
    private Quaternion[] originalLocalRotations; // Guardar rotacion original de cada pez
    private Rigidbody[] fishRbs;

    void Awake()
    {
        // Coger a todo los peces
        if ((allFishes == null || allFishes.Length == 0) && fishRoot != null)
        {
            allFishes = fishRoot.GetComponentsInChildren<Transform>(includeInactive: false);
        }

        originalLocalPositions = new Vector3[allFishes.Length];
        originalLocalRotations = new Quaternion[allFishes.Length];
        fishRbs = new Rigidbody[allFishes.Length];

        for (int i = 0; i < allFishes.Length; i++)
        {
            originalLocalPositions[i] = allFishes[i].localPosition;
            originalLocalRotations[i] = allFishes[i].localRotation;
            fishRbs[i] = allFishes[i].GetComponent<Rigidbody>();
            if (fishRbs[i] == null)
            {
                fishRbs[i] = allFishes[i].gameObject.AddComponent<Rigidbody>();
            }
            fishRbs[i].useGravity = false;
            fishRbs[i].linearDamping = 1.2f; // Amortiguacion para parar mas natural
            fishRbs[i].angularDamping = 1.5f;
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

            Debug.Log($"playerInteraction = {playerInteraction != null}");

            if (playerInteraction != null)
            {
                playerInteraction.currentFishGroup = null;
                playerInteraction.OpenInteractionDialog(this);
            }

            if (playerInteraction != null)
            {
                Debug.Log($"currentFishGroup = {playerInteraction.currentFishGroup}");
                Debug.Log($"blockPlayerMovement = {playerInteraction.blockPlayerMovement}");
            }

            if (playerInteraction != null && playerInteraction.currentFishGroup == null)
            {
                Debug.Log("Calling OpenInteractionDialog...");
                playerInteraction.OpenInteractionDialog(this);
            }
            else
            {
                Debug.Log("OpenInteractionDialog was NOT called.");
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


    // Si decide molestar, los peces se separan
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
            if (fishRbs[i].linearVelocity.magnitude > maxScatterSpeed)
            {
                fishRbs[i].linearVelocity = fishRbs[i].linearVelocity.normalized * maxScatterSpeed;
            }
        }
    }

    // Si decide no molestar, los peces no se separan
    public void RespectFish()
    {
        Debug.Log("Choosing not to disturb the school of fish");
    }

    void ResetFishPosition()
    {
        isScattered = false;
        for (int i = 0; i < allFishes.Length; i++)
        {
            allFishes[i].localPosition = originalLocalPositions[i];
            allFishes[i].localRotation = originalLocalRotations[i]; // Recuperar rotacion original
            fishRbs[i].linearVelocity = Vector3.zero;
        }
    }
}