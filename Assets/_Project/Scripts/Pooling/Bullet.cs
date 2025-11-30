using UnityEngine;
using System.Collections;

namespace Pooling.Examples
{
    public class Bullet : MonoBehaviour, IPoolable
    {
        public float LifeTime = 2f;

        public void OnSpawn()
        {
            Debug.Log($"{name} spawned!");
            StartCoroutine(DespawnRoutine());
        }

        public void OnDespawn()
        {
            Debug.Log($"{name} despawned!");
            StopAllCoroutines();
        }

        private IEnumerator DespawnRoutine()
        {
            yield return new WaitForSeconds(LifeTime);
            PoolManager.Instance.Despawn(gameObject);
        }
    }
}
