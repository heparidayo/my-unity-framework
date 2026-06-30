using UnityEngine;

public class PresentationManager : Singleton<PresentationManager>
{
    private PresentationConfig _currentConfig;

    public PresentationConfig CurrentConfig => _currentConfig;

    public void Apply(PresentationConfig config)
    {
        _currentConfig = config;
        if (_currentConfig == null)
            return;

        ApplyEnvironment(_currentConfig);
        ApplyMainCamera(_currentConfig);

        if (CameraManager.HasInstance)
            CameraManager.Instance.ApplyPresentation(_currentConfig);
    }

    public void ApplyDefaultFromResources(string resourceKey = "PresentationConfig")
    {
        PresentationConfig config = ResourceManager.Instance.Get<PresentationConfig>(resourceKey);
        if (config != null)
        {
            Apply(config);
            return;
        }

        Debug.LogWarning($"PresentationManager: PresentationConfig not found at Resources/{resourceKey}");
    }

    private void ApplyEnvironment(PresentationConfig config)
    {
        RenderSettings.fog = config.EnableFog;
        RenderSettings.fogMode = config.FogMode;
        RenderSettings.fogColor = config.FogColor;
        RenderSettings.fogDensity = config.FogDensity;
        RenderSettings.skybox = config.SkyboxMaterial;
        RenderSettings.ambientLight = config.AmbientLight;
        RenderSettings.reflectionIntensity = config.ReflectionIntensity;
    }

    private void ApplyMainCamera(PresentationConfig config)
    {
        Camera camera = Camera.main;
        if (camera == null)
            camera = FindFirstObjectByType<Camera>();

        if (camera == null)
            return;

        camera.backgroundColor = config.CameraBackgroundColor;
        camera.fieldOfView = config.FieldOfView;
        camera.orthographic = config.ForceOrthographic;
        if (config.ForceOrthographic)
            camera.orthographicSize = config.OrthographicSize;
    }
}
