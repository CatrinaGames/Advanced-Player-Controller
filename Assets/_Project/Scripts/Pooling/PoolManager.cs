using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace Pooling
{
    public class PoolManager : MonoBehaviour
    {
        public static PoolManager Instance { get; private set; }

        [SerializeField] private List<PoolConfig> _predefinedPools;

        // Map: Prefab -> ObjectPool
        private Dictionary<GameObject, IObjectPool<GameObject>> _pools = new Dictionary<GameObject, IObjectPool<GameObject>>();

        // Map: Instance -> Pool (to know where to return it)
        private Dictionary<GameObject, IObjectPool<GameObject>> _activeObjectPools = new Dictionary<GameObject, IObjectPool<GameObject>>();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            InitializePools();
        }

        private void InitializePools()
        {
            if (_predefinedPools == null) return;

            foreach (var config in _predefinedPools)
            {
                if (config == null || config.Prefab == null) continue;
                CreatePool(config);
            }
        }

        public void CreatePool(PoolConfig config)
        {
            if (_pools.ContainsKey(config.Prefab))
            {
                Debug.LogWarning($"Pool for {config.Prefab.name} already exists.");
                return;
            }

            // We need to define the pool variable first so we can close over it,
            // but ObjectPool requires functions in constructor.
            // We can use a proxy or simply rely on looking up _pools[config.Prefab] inside the actions,
            // assuming the pool is added to the dictionary immediately after creation.
            // But ActionOnGet runs during pool.Get().

            IObjectPool<GameObject> pool = null;

            pool = new ObjectPool<GameObject>(
                createFunc: () => CreateFunc(config.Prefab),
                actionOnGet: (obj) => ActionOnGet(obj, pool),
                actionOnRelease: ActionOnRelease,
                actionOnDestroy: ActionOnDestroy,
                collectionCheck: config.CollectionCheck,
                defaultCapacity: config.DefaultCapacity,
                maxSize: config.MaxSize
            );

            _pools.Add(config.Prefab, pool);

            // Preload
            if (config.PreloadCount > 0)
            {
                var preloaded = new List<GameObject>();
                for (int i = 0; i < config.PreloadCount; i++)
                {
                    preloaded.Add(pool.Get());
                }
                foreach (var obj in preloaded)
                {
                    pool.Release(obj);
                }
            }
        }

        private GameObject CreateFunc(GameObject prefab)
        {
            GameObject obj = Instantiate(prefab);
            obj.transform.SetParent(transform);
            obj.SetActive(false);
            return obj;
        }

        private void ActionOnGet(GameObject obj, IObjectPool<GameObject> pool)
        {
            if (obj == null) return;

            // Register instance -> pool mapping IMMEDIATELY before OnSpawn
            _activeObjectPools[obj] = pool;

            obj.SetActive(true);
            var poolables = obj.GetComponents<IPoolable>();
            foreach (var poolable in poolables)
            {
                poolable.OnSpawn();
            }
        }

        private void ActionOnRelease(GameObject obj)
        {
            if (obj == null) return;

            var poolables = obj.GetComponents<IPoolable>();
            foreach (var poolable in poolables)
            {
                poolable.OnDespawn();
            }
            obj.SetActive(false);

            // Reset parent to the pool manager transform (or a dedicated root)
            // to ensure it is not destroyed if the temporary parent is destroyed.
            obj.transform.SetParent(transform);

            if (_activeObjectPools.ContainsKey(obj))
            {
                _activeObjectPools.Remove(obj);
            }
        }

        private void ActionOnDestroy(GameObject obj)
        {
            if (obj != null)
            {
                Destroy(obj);
            }
        }

        public GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation, Transform parent = null)
        {
            if (!_pools.TryGetValue(prefab, out var pool))
            {
                Debug.LogWarning($"No pool found for {prefab.name}. Creating default pool.");
                var config = ScriptableObject.CreateInstance<PoolConfig>();
                config.Prefab = prefab;
                CreatePool(config);
                pool = _pools[prefab];
            }

            // pool.Get() triggers ActionOnGet, which registers the instance in _activeObjectPools
            GameObject instance = pool.Get();

            instance.transform.SetPositionAndRotation(position, rotation);
            if (parent != null)
            {
                instance.transform.SetParent(parent);
            }

            return instance;
        }

        public void Despawn(GameObject instance)
        {
            if (instance == null) return;

            if (_activeObjectPools.TryGetValue(instance, out var pool))
            {
                pool.Release(instance);
            }
            else
            {
                Debug.LogWarning($"Object {instance.name} was not spawned from PoolManager or has already been despawned. Destroying it.");
                Destroy(instance);
            }
        }
    }
}
