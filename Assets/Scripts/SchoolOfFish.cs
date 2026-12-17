using UnityEngine;

public class SchoolOfFish : MonoBehaviour
{
    // Referencias
    public GameObject fishVisual;
    public ParticleSystem bubbles;

    // Guardar todos los Renderer de los peces
    private Renderer[] fishRenderers;

    private bool interactionFinished = false;

    void Awake()
    {
        // Obtener todos los Renderer de los peces
        if (fishVisual != null)
        {
            fishRenderers =
                fishVisual.GetComponentsInChildren<Renderer>(true);
        }
        else
        {
            Debug.LogError("FishVisual no esta asignado: " + gameObject.name);
        }

        // Las burbujas no deben aparecer al empezar
        if (bubbles != null)
        {
            bubbles.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        PlayerInteraction interaction =
            other.GetComponent<PlayerInteraction>();

        if (interaction != null)
        {
            interaction.OnFishEntered(this);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        PlayerInteraction interaction =
            other.GetComponent<PlayerInteraction>();

        if (interaction != null)
        {
            interaction.OnFishExited(this);
        }

        // Cuando el jugador sale, recuperar los peces
        RestoreFish();
    }

    // Cuando termina la interaccion
    public void FinishFishInteraction()
    {
        if (interactionFinished)
            return;

        interactionFinished = true;

        // Ocultar visualmente los peces
        foreach (Renderer fish in fishRenderers)
        {
            fish.enabled = false;
        }

        // Mostrar burbujas
        if (bubbles != null)
        {
            bubbles.Play();
        }

        Debug.Log("Los peces han desaparecido.");
    }

    // Cuando el jugador sale del area
    private void RestoreFish()
    {
        if (!interactionFinished)
            return;

        // Volver a mostrar los peces
        foreach (Renderer fish in fishRenderers)
        {
            fish.enabled = true;
        }

        // Detener y limpiar las burbujas
        if (bubbles != null)
        {
            bubbles.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );
        }

        interactionFinished = false;

        Debug.Log("Los peces han vuelto a aparecer.");
    }
}