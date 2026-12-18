using UnityEngine;
using System.Collections;

public class WorldMusicManager : MonoBehaviour
{
    [Header("Music Sources")]
    public AudioSource normalSource;
    public AudioSource dystopiaSource;

    [Header("Dystopia Volume Adjustment")]
    [Range(0f, 1f)]
    public float dystopiaVolumeMultiplier = 0.5f;

    [Header("Transition Settings")]
    public float fadeDuration = 2f;

    private AudioSource currentSource;
    private Coroutine fadeCoroutine;
    private WorldManager worldManager;

    // Save volume settings
    private float normalMaxVolume;
    private float dystopiaMaxVolume;

    void Start()
    {
        worldManager = WorldManager.Instance;

        if (worldManager == null)
        {
            Debug.LogError("WorldManager not found!");
            return;
        }

        if (normalSource == null || dystopiaSource == null)
        {
            Debug.LogError("Please assign both Audio Sources!");
            return;
        }

        // Listen to world state changes
        worldManager.OnWorldStateChanged += HandleWorldStateChanged;

        // Read volume settings from Inspector
        normalMaxVolume = normalSource.volume;

        // Reduce Dystopia music volume
        dystopiaMaxVolume =
            dystopiaSource.volume * dystopiaVolumeMultiplier;

        // Set initial music
        if (worldManager.CurrentWorldType ==
            WorldManager.WorldType.Dystopia)
        {
            currentSource = dystopiaSource;
        }
        else
        {
            currentSource = normalSource;
        }

        // Audio settings
        normalSource.playOnAwake = false;
        dystopiaSource.playOnAwake = false;

        normalSource.loop = true;
        dystopiaSource.loop = true;

        normalSource.spatialBlend = 0f;
        dystopiaSource.spatialBlend = 0f;

        // Stop both tracks
        normalSource.Stop();
        dystopiaSource.Stop();

        normalSource.volume = 0f;
        dystopiaSource.volume = 0f;

        // Play initial music
        currentSource.volume = GetTargetVolume(currentSource);
        currentSource.Play();

        Debug.Log("Initial Music: " + currentSource.name);
    }

    // Detect world changes
    private void HandleWorldStateChanged(float newWorldState)
    {
        AudioSource targetSource;

        if (worldManager.CurrentWorldType ==
            WorldManager.WorldType.Dystopia)
        {
            targetSource = dystopiaSource;
        }
        else
        {
            targetSource = normalSource;
        }

        if (targetSource == currentSource)
            return;

        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
        }

        currentSource = targetSource;

        fadeCoroutine = StartCoroutine(FadeMusic(targetSource));
    }

    // Crossfade between music tracks
    private IEnumerator FadeMusic(AudioSource targetSource)
    {
        AudioSource otherSource =
            targetSource == normalSource
            ? dystopiaSource
            : normalSource;

        if (!targetSource.isPlaying)
        {
            targetSource.Play();
        }

        float startTargetVolume = targetSource.volume;
        float startOtherVolume = otherSource.volume;

        float targetMaxVolume = GetTargetVolume(targetSource);

        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(timer / fadeDuration);

            targetSource.volume =
                Mathf.Lerp(startTargetVolume, targetMaxVolume, t);

            otherSource.volume =
                Mathf.Lerp(startOtherVolume, 0f, t);

            yield return null;
        }

        targetSource.volume = targetMaxVolume;
        otherSource.volume = 0f;

        otherSource.Stop();

        fadeCoroutine = null;
    }

    // Get target volume
    private float GetTargetVolume(AudioSource source)
    {
        if (source == normalSource)
            return normalMaxVolume;

        return dystopiaMaxVolume;
    }

    private void OnDestroy()
    {
        if (worldManager != null)
        {
            worldManager.OnWorldStateChanged -= HandleWorldStateChanged;
        }
    }
}

