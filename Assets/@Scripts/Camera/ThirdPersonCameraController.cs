using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Camera))]
public class ThirdPersonCameraController : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform _target;
    [SerializeField] private Vector3 _targetOffset = new Vector3(0f, 1.6f, 0f);

    [Header("Camera")]
    [SerializeField] private Vector3 _cameraOffset = new Vector3(0f, 2.2f, -4.5f);
    [SerializeField] private float _positionSharpness = 12f;
    [SerializeField] private float _rotationSharpness = 18f;
    [SerializeField] private float _yaw;
    [SerializeField] private float _pitch = 12f;
    [SerializeField] private float _minPitch = -25f;
    [SerializeField] private float _maxPitch = 65f;

    [Header("Input")]
    [SerializeField] private bool _useMouseInput = true;
    [SerializeField] private bool _lockCursor = true;
    [SerializeField] private float _mouseSensitivity = 3f;

    [Header("Collision")]
    [SerializeField] private LayerMask _obstructionMask = ~0;
    [SerializeField] private float _collisionRadius = 0.25f;
    [SerializeField] private float _minimumDistance = 1.25f;

    private Vector3 _positionVelocity;

    public Transform Target => _target;

    private void Awake()
    {
    }

    private void OnEnable()
    {
        CameraManager.Instance.Register(this);
        ApplyCursorState();
    }

    private void OnDisable()
    {
        if (CameraManager.HasInstance)
            CameraManager.Instance.Unregister(this);
    }

    private void LateUpdate()
    {
        if (_target == null)
            return;

        if (_useMouseInput)
            ReadMouseInput();

        Quaternion orbitRotation = Quaternion.Euler(_pitch, _yaw, 0f);
        Vector3 pivot = _target.position + _targetOffset;
        Vector3 desiredPosition = pivot + orbitRotation * _cameraOffset;
        Vector3 resolvedPosition = ResolveCollision(pivot, desiredPosition);

        transform.position = Vector3.SmoothDamp(
            transform.position,
            resolvedPosition,
            ref _positionVelocity,
            1f / Mathf.Max(_positionSharpness, 0.01f));

        Vector3 lookDirection = pivot - transform.position;
        if (lookDirection.sqrMagnitude > 0.0001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(lookDirection.normalized, Vector3.up);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                Time.deltaTime * _rotationSharpness);
        }
    }

    public void SetTarget(Transform target, bool snapToTarget = true)
    {
        _target = target;

        if (_target != null && snapToTarget)
        {
            _yaw = _target.eulerAngles.y;
            _positionVelocity = Vector3.zero;
            transform.position = _target.position + _targetOffset + Quaternion.Euler(_pitch, _yaw, 0f) * _cameraOffset;
            transform.LookAt(_target.position + _targetOffset);
        }
    }

    public void SetCameraOffset(Vector3 cameraOffset)
    {
        _cameraOffset = cameraOffset;
    }

    public void SetTargetOffset(Vector3 targetOffset)
    {
        _targetOffset = targetOffset;
    }

    public void ApplyProfile(PresentationConfig config)
    {
        if (config == null)
            return;

        _cameraOffset = config.CameraOffset;
        _targetOffset = config.TargetOffset;
        _positionSharpness = config.PositionSharpness;
        _rotationSharpness = config.RotationSharpness;
        _minPitch = config.MinPitch;
        _maxPitch = config.MaxPitch;
        _collisionRadius = config.CameraCollisionRadius;
        _minimumDistance = config.MinimumCameraDistance;
        _mouseSensitivity = config.MouseSensitivity;
        _useMouseInput = config.UseMouseInput;
        _lockCursor = config.LockCursor;

        ApplyCursorState();
    }

    public void SetMouseLookEnabled(bool enabled)
    {
        _useMouseInput = enabled;
        ApplyCursorState();
    }

    private void ReadMouseInput()
    {
        if (Application.isFocused == false)
            return;

        _yaw += Input.GetAxis("Mouse X") * _mouseSensitivity;
        _pitch -= Input.GetAxis("Mouse Y") * _mouseSensitivity;
        _pitch = Mathf.Clamp(_pitch, _minPitch, _maxPitch);
    }

    private Vector3 ResolveCollision(Vector3 pivot, Vector3 desiredPosition)
    {
        Vector3 direction = desiredPosition - pivot;
        float distance = direction.magnitude;
        if (distance <= 0.0001f)
            return desiredPosition;

        direction /= distance;

        if (Physics.SphereCast(
                pivot,
                _collisionRadius,
                direction,
                out RaycastHit hit,
                distance,
                _obstructionMask,
                QueryTriggerInteraction.Ignore))
        {
            float adjustedDistance = Mathf.Max(hit.distance - _collisionRadius, _minimumDistance);
            return pivot + direction * adjustedDistance;
        }

        return desiredPosition;
    }

    private void ApplyCursorState()
    {
        if (_lockCursor == false || Application.isFocused == false)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            return;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
