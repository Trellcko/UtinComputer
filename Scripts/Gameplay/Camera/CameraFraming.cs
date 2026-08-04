using UnityEngine;

namespace Trell.TestTaks.Gameplay.Cameras
{
    [ExecuteAlways]
    [RequireComponent(typeof(Camera))]
    public sealed class CameraFraming : MonoBehaviour
    {
        [SerializeField] private Transform _player;
        [SerializeField] private Transform _door;
        [SerializeField, Min(0.01f)] private float _padding = 1.2f;
        [SerializeField, Min(0f)] private float _minimumDistance = 10f;
        [SerializeField, Range(15f, 85f)] private float _tiltAngle = 55f;
        [SerializeField, Range(-45f, 45f)] private float _sideAngle = 18f;
        [SerializeField, Range(0f, 1f)] private float _focusAlongPath = 0.58f;
        [SerializeField, Min(0f)] private float _smoothTime = 0.25f;
        [SerializeField, Min(0f)] private float _rotationSmoothSpeed = 8f;

        private Camera _camera;
        private Vector3 _velocity;

        private void OnEnable()
        {
            _camera = GetComponent<Camera>();
            UpdateFraming(true);
        }

        private void LateUpdate()
        {
            UpdateFraming(!Application.isPlaying);
        }

        private void UpdateFraming(bool immediately)
        {
            if (_camera == null || _player == null || _door == null)
            {
                return;
            }

            Vector3 path = _door.position - _player.position;
            Vector3 groundDirection = Vector3.ProjectOnPlane(path, Vector3.up).normalized;

            if (groundDirection.sqrMagnitude < 0.001f)
            {
                groundDirection = Vector3.forward;
            }

            Vector3 angledGroundDirection = Quaternion.AngleAxis(
                _sideAngle,
                Vector3.up) * groundDirection;
            float tiltRadians = _tiltAngle * Mathf.Deg2Rad;
            Vector3 viewDirection = angledGroundDirection * Mathf.Cos(tiltRadians)
                + Vector3.down * Mathf.Sin(tiltRadians);
            Quaternion targetRotation = Quaternion.LookRotation(viewDirection, Vector3.up);
            Vector3 focus = Vector3.Lerp(_player.position, _door.position, _focusAlongPath);

            float verticalHalfFov = _camera.fieldOfView * 0.5f * Mathf.Deg2Rad;
            Vector3 cameraUp = targetRotation * Vector3.up;
            float projectedPathLength = Mathf.Abs(Vector3.Dot(path, cameraUp));
            float requiredDistance = projectedPathLength * 0.5f * _padding
                / Mathf.Tan(verticalHalfFov);
            float distance = Mathf.Max(_minimumDistance, requiredDistance);
            Vector3 targetPosition = focus - viewDirection * distance;

            if (immediately)
            {
                transform.SetPositionAndRotation(targetPosition, targetRotation);
                return;
            }

            transform.position = Vector3.SmoothDamp(
                    transform.position,
                    targetPosition,
                    ref _velocity,
                    _smoothTime);
            float rotationLerp = 1f - Mathf.Exp(-_rotationSmoothSpeed * Time.deltaTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationLerp);
        }
    }
}
