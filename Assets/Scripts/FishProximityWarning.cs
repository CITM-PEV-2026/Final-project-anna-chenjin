using UnityEngine;

public class FishProximityWarning : MonoBehaviour
{
    private PlayerInteraction playerInteraction;

    private void Start()
    {
        playerInteraction = FindFirstObjectByType<PlayerInteraction>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (playerInteraction == null) return;

        SchoolOfFish fish = GetComponent<SchoolOfFish>();

        if (fish != null)
            playerInteraction.OnFishEntered(fish);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (playerInteraction == null) return;

        SchoolOfFish fish = GetComponent<SchoolOfFish>();

        if (fish != null)
            playerInteraction.OnFishExited(fish);
    }
}
