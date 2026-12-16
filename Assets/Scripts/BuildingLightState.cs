using UnityEngine;

public class BuildingLightState : MonoBehaviour
{
    //Material
    public Renderer lightRenderer;
    public Material lightMaterial;

    //Thresholds
    public float thresholdUtopia = 1f;
    public float thresholdDistopia = -1f;

    //Emission Colors
    public Color neutralColor = Color.white;
    public Color utopiaColor = new Color(1f, 0.78f, 0.35f);
    public Color distopiaColor = new Color(1f, 0.05f, 0.02f);

    //Emission Strength
    public float neutralStrength = 1f;
    public float utopiaStrength = 2f;
    public float distopiaStrength = 2.5f;

    private Material runtimeMaterial;

    private void Start()
    {
        if (lightMaterial != null)
        {
            runtimeMaterial = lightMaterial;
        }
        else if (lightRenderer != null)
        {
            // Cambiar material
            runtimeMaterial = lightRenderer.material;
        }

        if (runtimeMaterial == null)
        {
            Debug.LogWarning("BuildingLightState: No material assigned.");
            return;
        }

        UpdateLightVisual(WorldManager.Instance.WorldState);
        WorldManager.Instance.OnWorldStateChanged += UpdateLightVisual;
    }

    private void OnDestroy()
    {
        if (WorldManager.Instance != null)
        {
            WorldManager.Instance.OnWorldStateChanged -= UpdateLightVisual;
        }
    }

    private void UpdateLightVisual(float state)
    {
        if (runtimeMaterial == null) return;

        Color targetColor;
        float targetStrength;

        if (state >= thresholdUtopia)
        {
            targetColor = utopiaColor;
            targetStrength = utopiaStrength;
        }
        else if (state <= thresholdDistopia)
        {
            targetColor = distopiaColor;
            targetStrength = distopiaStrength;
        }
        else
        {
            targetColor = neutralColor;
            targetStrength = neutralStrength;
        }

        if (runtimeMaterial.HasProperty("_EmissionColor"))
        {
            runtimeMaterial.SetColor("_EmissionColor", targetColor);
        }

        if (runtimeMaterial.HasProperty("_Emission"))
        {
            runtimeMaterial.SetColor("_Emission", targetColor);
        }

        // Controlar intensidad
        if (runtimeMaterial.HasProperty("_EmissionStrength"))
        {
            runtimeMaterial.SetFloat("_EmissionStrength", targetStrength);
        }
    }
}
