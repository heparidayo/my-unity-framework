using UnityEngine;

public class CameraManager : Singleton<CameraManager>
{
    public static bool HasInstance => _hasInstance;

    private static bool _hasInstance;
    private ThirdPersonCameraController _thirdPersonCamera;

    private void Awake()
    {
        _hasInstance = true;
    }

    private void OnDestroy()
    {
        _thirdPersonCamera = null;
        _hasInstance = false;
    }

    public void Register(ThirdPersonCameraController controller)
    {
        if (controller == null)
            return;

        _thirdPersonCamera = controller;
    }

    public void Unregister(ThirdPersonCameraController controller)
    {
        if (_thirdPersonCamera == controller)
            _thirdPersonCamera = null;
    }

    public void BindTarget(Transform target, bool snapToTarget = true)
    {
        if (_thirdPersonCamera == null)
        {
            ThirdPersonCameraController controller = FindFirstObjectByType<ThirdPersonCameraController>();
            if (controller != null)
                Register(controller);
        }

        _thirdPersonCamera?.SetTarget(target, snapToTarget);
    }

    public void ApplyPresentation(PresentationConfig config)
    {
        if (_thirdPersonCamera != null)
            _thirdPersonCamera.ApplyProfile(config);
    }

    public void SetMouseLookEnabled(bool enabled)
    {
        if (_thirdPersonCamera != null)
            _thirdPersonCamera.SetMouseLookEnabled(enabled);
    }
}
