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
        // 优先使用手动指定的材质
        if (lightMaterial != null)
        {
            runtimeMaterial = lightMaterial;
        }
        else if (lightRenderer != null)
        {
            // 实例化材质，避免修改项目里的原始材质
            runtimeMaterial = lightRenderer.material;
        }

        if (runtimeMaterial == null)
        {
            Debug.LogWarning("BuildingLightState: No material assigned.");
            return;
        }

        UpdateLightVisual(WorldManager.Instance.worldState);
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

        // URP 中通常使用 _EmissionColor
        if (runtimeMaterial.HasProperty("_EmissionColor"))
        {
            runtimeMaterial.SetColor("_EmissionColor", targetColor);
        }

        // 旧版/其他 Shader 可能使用 _Emission
        if (runtimeMaterial.HasProperty("_Emission"))
        {
            runtimeMaterial.SetColor("_Emission", targetColor);
        }

        // 控制发光强度
        if (runtimeMaterial.HasProperty("_EmissionStrength"))
        {
            runtimeMaterial.SetFloat("_EmissionStrength", targetStrength);
        }
    }
}
