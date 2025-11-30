using UnityEngine;
using Pooling;

namespace Pooling.Examples
{
    public class PoolingTest : MonoBehaviour
    {
        public PoolConfig BulletPoolConfig;
        public float SpawnInterval = 0.5f;

        private float _timer;

        private void Start()
        {
            // Ensure pool is created if not already predefined
            if (BulletPoolConfig != null)
            {
                PoolManager.Instance.CreatePool(BulletPoolConfig);
            }
        }

        private void Update()
        {
            _timer += Time.deltaTime;
            if (_timer >= SpawnInterval)
            {
                _timer = 0;
                SpawnBullet();
            }
        }

        private void SpawnBullet()
        {
            if (BulletPoolConfig == null || BulletPoolConfig.Prefab == null) return;

            GameObject bullet = PoolManager.Instance.Spawn(
                BulletPoolConfig.Prefab,
                transform.position + Random.insideUnitSphere * 2f,
                Quaternion.identity
            );

            // Example of auto-despawn logic handled by the bullet itself or here?
            // Let's assume the bullet handles its own life, or we can force despawn here for test.
            // But usually bullet has a script.
        }
    }
}
