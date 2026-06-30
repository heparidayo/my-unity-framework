using UnityEngine;

[CreateAssetMenu(fileName = "PresentationConfig", menuName = "Config/PresentationConfig")]
public class PresentationConfig : ScriptableObject
{
    [Header("Environment")]
    [SerializeField] private bool _enableFog = true;
    [SerializeField] private FogMode _fogMode = FogMode.ExponentialSquared;
    [SerializeField] private Color _fogColor = new Color(0.55f, 0.62f, 0.62f, 1f);
    [SerializeField] private float _fogDensity = 0.012f;
    [SerializeField] private Material _skyboxMaterial;
    [SerializeField] private Color _ambientLight = new Color(0.72f, 0.72f, 0.72f, 1f);
    [SerializeField] private float _reflectionIntensity = 0.85f;

    [Header("Camera")]
    [SerializeField] private Color _cameraBackgroundColor = new Color(0.45f, 0.54f, 0.56f, 1f);
    [SerializeField] private float _fieldOfView = 60f;
    [SerializeField] private bool _forceOrthographic;
    [SerializeField] private float _orthographicSize = 5f;

    [Header("Third Person Defaults")]
    [SerializeField] private Vector3 _cameraOffset = new Vector3(0f, 2.2f, -4.5f);
    [SerializeField] private Vector3 _targetOffset = new Vector3(0f, 1.6f, 0f);
    [SerializeField] private float _positionSharpness = 12f;
    [SerializeField] private float _rotationSharpness = 18f;
    [SerializeField] private float _minPitch = -25f;
    [SerializeField] private float _maxPitch = 65f;
    [SerializeField] private float _mouseSensitivity = 3f;
    [SerializeField] private bool _useMouseInput = true;
    [SerializeField] private bool _lockCursor = true;
    [SerializeField] private float _cameraCollisionRadius = 0.25f;
    [SerializeField] private float _minimumCameraDistance = 1.25f;

    public bool EnableFog => _enableFog;
    public FogMode FogMode => _fogMode;
    public Color FogColor => _fogColor;
    public float FogDensity => _fogDensity;
    public Material SkyboxMaterial => _skyboxMaterial;
    public Color AmbientLight => _ambientLight;
    public float ReflectionIntensity => _reflectionIntensity;

    public Color CameraBackgroundColor => _cameraBackgroundColor;
    public float FieldOfView => _fieldOfView;
    public bool ForceOrthographic => _forceOrthographic;
    public float OrthographicSize => _orthographicSize;

    public Vector3 CameraOffset => _cameraOffset;
    public Vector3 TargetOffset => _targetOffset;
    public float PositionSharpness => _positionSharpness;
    public float RotationSharpness => _rotationSharpness;
    public float MinPitch => _minPitch;
    public float MaxPitch => _maxPitch;
    public float MouseSensitivity => _mouseSensitivity;
    public bool UseMouseInput => _useMouseInput;
    public bool LockCursor => _lockCursor;
    public float CameraCollisionRadius => _cameraCollisionRadius;
    public float MinimumCameraDistance => _minimumCameraDistance;
}
