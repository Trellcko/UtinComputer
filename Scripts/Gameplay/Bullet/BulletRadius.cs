using UnityEngine;

namespace Trell.TestTaks.Gameplay.Bullets
{
    [ExecuteAlways]
    public sealed class BulletRadius : MonoBehaviour
    {
        private const float VisualThickness = 0.02f;

        [SerializeField] private Transform _radiusVisual;
        [SerializeField] private float _groundHeight;

        public float CurrentBulletRadius { get; private set; }

        public void SetRadius(float radius)
        {
            CurrentBulletRadius = Mathf.Max(0f, radius);
            UpdateVisual();
        }

        private void UpdateVisual()
        {
            if (_radiusVisual == null)
            {
                return;
            }

            float parentScaleX = Mathf.Max(transform.lossyScale.x, Mathf.Epsilon);
            float parentScaleY = Mathf.Max(transform.lossyScale.y, Mathf.Epsilon);
            float parentScaleZ = Mathf.Max(transform.lossyScale.z, Mathf.Epsilon);
            float diameter = CurrentBulletRadius * 2f;

            _radiusVisual.localScale = new Vector3(
                diameter / parentScaleX,
                VisualThickness * 0.5f / parentScaleY,
                diameter / parentScaleZ);

            _radiusVisual.position = new Vector3(
                transform.position.x,
                _groundHeight + VisualThickness * 0.5f,
                transform.position.z);

            _radiusVisual.gameObject.SetActive(CurrentBulletRadius > 0f);
        }
    }
}
