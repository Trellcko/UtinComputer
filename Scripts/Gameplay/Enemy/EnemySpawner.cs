using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

namespace Trell.TestTaks.Gameplay.Enemies
{
    public sealed class EnemySpawner : MonoBehaviour
    {
        [SerializeField] private Enemy _enemyPrefab;
        [SerializeField, Min(0)] private int _enemyCount = 15;
        [SerializeField] private Transform _topLeftBound;
        [SerializeField] private Transform _bottomRightBound;
        [SerializeField] private Transform _enemyParent;
        [SerializeField] private float _heightOffset = 1f;

        [ContextMenu("Spawn Enemies")]
        private void SpawnEnemies()
        {
#if UNITY_EDITOR
            if (!ValidateSettings())
            {
                return;
            }

            RemoveSceneEnemies();

            Vector3 firstCorner = _topLeftBound.position;
            Vector3 secondCorner = _bottomRightBound.position;
            float minX = Mathf.Min(firstCorner.x, secondCorner.x);
            float maxX = Mathf.Max(firstCorner.x, secondCorner.x);
            float minZ = Mathf.Min(firstCorner.z, secondCorner.z);
            float maxZ = Mathf.Max(firstCorner.z, secondCorner.z);
            float spawnY = (firstCorner.y + secondCorner.y) * 0.5f + _heightOffset;

            for (int i = 0; i < _enemyCount; i++)
            {
                GameObject enemyObject = (GameObject)PrefabUtility.InstantiatePrefab(
                    _enemyPrefab.gameObject,
                    gameObject.scene);

                Undo.RegisterCreatedObjectUndo(enemyObject, "Spawn Enemies");
                enemyObject.name = $"Enemy_{i + 1:00}";
                enemyObject.transform.SetPositionAndRotation(
                    new Vector3(
                        Random.Range(minX, maxX),
                        spawnY,
                        Random.Range(minZ, maxZ)),
                    _enemyPrefab.transform.rotation);

                if (_enemyParent != null)
                {
                    Undo.SetTransformParent(enemyObject.transform, _enemyParent, "Parent Enemy");
                }
            }

            EditorSceneManager.MarkSceneDirty(gameObject.scene);
#endif
        }

#if UNITY_EDITOR
        private bool ValidateSettings()
        {
            if (_enemyPrefab != null && _topLeftBound != null && _bottomRightBound != null)
            {
                return true;
            }

            Debug.LogError(
                "EnemySpawner requires Enemy Prefab, Top Left Bound and Bottom Right Bound.",
                this);
            return false;
        }

        private void RemoveSceneEnemies()
        {
            Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsInactive.Include);

            foreach (Enemy enemy in enemies)
            {
                if (enemy.gameObject.scene == gameObject.scene &&
                    !EditorUtility.IsPersistent(enemy.gameObject))
                {
                    Undo.DestroyObjectImmediate(enemy.gameObject);
                }
            }
        }
#endif
    }
}
