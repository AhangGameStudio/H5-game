using UnityEngine;
using System.Collections.Generic;

namespace Game.Utils
{
    /// <summary>
    /// 对象池类，用于优化游戏中的对象创建和销毁，减少GC压力
    /// </summary>
    /// <typeparam name="T">要池化的对象类型</typeparam>
    public class ObjectPool<T> where T : Component
    {
        private readonly T prefab;
        private readonly Queue<T> pool = new Queue<T>();
        private readonly Transform parentTransform;
        private readonly int initialSize;
        
        /// <summary>
        /// 对象池构造函数
        /// </summary>
        /// <param name="prefab">要池化的对象预制体</param>
        /// <param name="initialSize">初始池大小</param>
        /// <param name="parentTransform">池化对象的父变换</param>
        public ObjectPool(T prefab, int initialSize = 10, Transform parentTransform = null)
        {
            this.prefab = prefab;
            this.initialSize = initialSize;
            this.parentTransform = parentTransform;
            
            // 初始化对象池
            InitializePool();
        }
        
        /// <summary>
        /// 初始化对象池
        /// </summary>
        private void InitializePool()
        {
            for (int i = 0; i < initialSize; i++)
            {
                CreateObject();
            }
        }
        
        /// <summary>
        /// 创建新对象并添加到池中
        /// </summary>
        /// <returns>创建的对象</returns>
        private T CreateObject()
        {
            T obj = Object.Instantiate(prefab, parentTransform);
            obj.gameObject.SetActive(false);
            pool.Enqueue(obj);
            return obj;
        }
        
        /// <summary>
        /// 从对象池获取一个对象
        /// </summary>
        /// <returns>从池中获取的对象</returns>
        public T GetObject()
        {
            if (pool.Count == 0)
            {
                CreateObject();
            }
            
            T obj = pool.Dequeue();
            obj.gameObject.SetActive(true);
            return obj;
        }
        
        /// <summary>
        /// 将对象放回对象池
        /// </summary>
        /// <param name="obj">要放回池中的对象</param>
        public void ReturnObject(T obj)
        {
            obj.gameObject.SetActive(false);
            pool.Enqueue(obj);
        }
        
        /// <summary>
        /// 清空对象池
        /// </summary>
        public void ClearPool()
        {
            while (pool.Count > 0)
            {
                T obj = pool.Dequeue();
                Object.Destroy(obj.gameObject);
            }
        }
        
        /// <summary>
        /// 获取当前池中对象数量
        /// </summary>
        public int PoolCount => pool.Count;
        
        /// <summary>
        /// 获取初始池大小
        /// </summary>
        public int InitialSize => initialSize;
    }
    
    /// <summary>
    /// 对象池管理器类，用于管理多个对象池
    /// </summary>
    public class ObjectPoolManager : MonoBehaviour
    {
        public static ObjectPoolManager Instance { get; private set; }
        
        private Dictionary<string, object> pools = new Dictionary<string, object>();
        
        private void Awake()
        {
            // 实现单例模式
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }
        
        /// <summary>
        /// 创建或获取对象池
        /// </summary>
        /// <typeparam name="T">要池化的对象类型</typeparam>
        /// <param name="poolName">对象池名称</param>
        /// <param name="prefab">要池化的对象预制体</param>
        /// <param name="initialSize">初始池大小</param>
        /// <returns>对象池实例</returns>
        public ObjectPool<T> GetOrCreatePool<T>(string poolName, T prefab, int initialSize = 10) where T : Component
        {
            if (!pools.ContainsKey(poolName))
            {
                ObjectPool<T> pool = new ObjectPool<T>(prefab, initialSize, transform);
                pools[poolName] = pool;
                return pool;
            }
            
            return pools[poolName] as ObjectPool<T>;
        }
        
        /// <summary>
        /// 从指定对象池获取对象
        /// </summary>
        /// <typeparam name="T">要获取的对象类型</typeparam>
        /// <param name="poolName">对象池名称</param>
        /// <returns>从池中获取的对象</returns>
        public T GetObject<T>(string poolName) where T : Component
        {
            if (pools.ContainsKey(poolName))
            {
                ObjectPool<T> pool = pools[poolName] as ObjectPool<T>;
                if (pool != null)
                {
                    return pool.GetObject();
                }
            }
            
            Debug.LogError($"ObjectPool {poolName} not found or invalid type");
            return null;
        }
        
        /// <summary>
        /// 将对象放回指定对象池
        /// </summary>
        /// <typeparam name="T">要放回的对象类型</typeparam>
        /// <param name="poolName">对象池名称</param>
        /// <param name="obj">要放回池中的对象</param>
        public void ReturnObject<T>(string poolName, T obj) where T : Component
        {
            if (pools.ContainsKey(poolName))
            {
                ObjectPool<T> pool = pools[poolName] as ObjectPool<T>;
                if (pool != null)
                {
                    pool.ReturnObject(obj);
                }
            }
        }
        
        /// <summary>
        /// 清空指定对象池
        /// </summary>
        /// <param name="poolName">对象池名称</param>
        public void ClearPool(string poolName)
        {
            if (pools.ContainsKey(poolName))
            {
                var pool = pools[poolName];
                var clearMethod = pool.GetType().GetMethod("ClearPool");
                if (clearMethod != null)
                {
                    clearMethod.Invoke(pool, null);
                }
                pools.Remove(poolName);
            }
        }
        
        /// <summary>
        /// 清空所有对象池
        /// </summary>
        public void ClearAllPools()
        {
            foreach (var poolName in new List<string>(pools.Keys))
            {
                ClearPool(poolName);
            }
        }
        
        /// <summary>
        /// 获取指定对象池的当前大小
        /// </summary>
        /// <param name="poolName">对象池名称</param>
        /// <returns>对象池当前大小</returns>
        public int GetPoolCount(string poolName)
        {
            if (pools.ContainsKey(poolName))
            {
                var pool = pools[poolName];
                var countProperty = pool.GetType().GetProperty("PoolCount");
                if (countProperty != null)
                {
                    return (int)countProperty.GetValue(pool);
                }
            }
            
            return 0;
        }
    }
}