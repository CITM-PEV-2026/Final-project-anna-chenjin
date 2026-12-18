
using UnityEngine;
using System.Collections;

public class WorldParticleManager : MonoBehaviour
{
    [Header("Bubble Particle Systems")]
    public ParticleSystem[] bubbleSystems;

    [Header("Normal World Color")]
    public Color normalColor = new Color(0.35f, 0.75f, 1f, 1f);

    [Header("Dystopia World Color")]
    public Color dystopiaColor = new Color(1f, 0.12f, 0.06f, 1f);

    [Header("Color Transition")]
    public float transitionDuration = 1.5f;

    private WorldManager worldManager;
    private Coroutine colorCoroutine;
    private Color currentColor;

    void Start()
    {
        worldManager = WorldManager.Instance;

        if (worldManager == null)
        {
            Debug.LogError("WorldManager not found!");
            return;
        }

        if (bubbleSystems == null || bubbleSystems.Length == 0)
        {
            Debug.LogError("Please assign Bubble Particle Systems!");
            return;
        }

        // Set initial color
        currentColor = GetWorldColor();

        ApplyColor(currentColor);

        // Listen to world changes
        worldManager.OnWorldStateChanged += HandleWorldStateChanged;

        Debug.Log("Bubble color initialized.");
    }

    // Get color according to current world
    private Color GetWorldColor()
    {
        if (worldManager.CurrentWorldType ==
            WorldManager.WorldType.Dystopia)
        {
            return dystopiaColor;
        }

        return normalColor;
    }

    // Detect world changes
    private void HandleWorldStateChanged(float newWorldState)
    {
        Color targetColor = GetWorldColor();

        if (colorCoroutine != null)
        {
            StopCoroutine(colorCoroutine);
        }

        colorCoroutine = StartCoroutine(
            ChangeColor(targetColor)
        );
    }

    // Smooth color transition
    private IEnumerator ChangeColor(Color targetColor)
    {
        Color startColor = currentColor;

        float timer = 0f;

        while (timer < transitionDuration)
        {
            timer += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(
                timer / transitionDuration
            );

            Color newColor = Color.Lerp(
                startColor,
                targetColor,
                t
            );

            ApplyColor(newColor);

            yield return null;
        }

        ApplyColor(targetColor);

        currentColor = targetColor;

        colorCoroutine = null;
    }

    // Apply color to all bubble systems
    private void ApplyColor(Color color)
    {
        foreach (ParticleSystem ps in bubbleSystems)
        {
            if (ps == null)
                continue;

            var main = ps.main;
            main.startColor = color;
        }
    }

    private void OnDestroy()
    {
        if (worldManager != null)
        {
            worldManager.OnWorldStateChanged -= HandleWorldStateChanged;
        }
    }
}
