using UnityEngine;

namespace Pooling
{
    [CreateAssetMenu(fileName = "NewPoolConfig", menuName = "Pooling/Pool Config")]
    public class PoolConfig : ScriptableObject
    {
        [Tooltip("The prefab to spawn.")]
        public GameObject Prefab;

        [Tooltip("Initial number of items to pre-fill the pool with.")]
        public int PreloadCount = 0;

        [Tooltip("Default capacity of the pool.")]
        public int DefaultCapacity = 10;

        [Tooltip("Maximum size of the pool. If exceeded, items will be destroyed instead of returned to pool.")]
        public int MaxSize = 100;

        [Tooltip("Performs internal checks to ensure an item is not returned to the pool twice. Can be disabled for performance.")]
        public bool CollectionCheck = true;
    }
}
