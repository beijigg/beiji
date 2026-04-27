using UnityEngine;

public class EnvironmentLightingController : MonoBehaviour
{
    [ColorUsage(false, true)]
    public Color ambientColor = Color.gray;

    private void OnEnable()
    {
        SetAmbientColor();
    }
    public void SetAmbientColor()
    {
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = ambientColor;
    }
}