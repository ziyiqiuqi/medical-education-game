using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 对象池 - 提高性能，复用游戏对象
/// </summary>
public class ObjectPool : MonoBehaviour
{
    [System.Serializable]
    public class PoolItem
    {
        public GameObject prefab;
        public int initialSize = 10;
    }

    [SerializeField] private PoolItem[] poolItems;
    private Dictionary<GameObject, Queue<GameObject>> _pools = new Dictionary<GameObject, Queue<GameObject>>();

    private void Start()
    {
        InitializePools();
    }

    /// <summary>
    /// 初始化对象池
    /// </summary>
    private void InitializePools()
    {
        foreach (var item in poolItems)
        {
            if (item.prefab == null)
                continue;

            Queue<GameObject> pool = new Queue<GameObject>();
            
            for (int i = 0; i < item.initialSize; i++)
            {
                GameObject obj = Instantiate(item.prefab, transform);
                obj.SetActive(false);
                pool.Enqueue(obj);
            }
            
            _pools[item.prefab] = pool;
        }
    }

    /// <summary>
    /// 从池中获取对象
    /// </summary>
    public GameObject GetObject(GameObject prefab)
    {
        if (!_pools.ContainsKey(prefab))
        {
            _pools[prefab] = new Queue<GameObject>();
        }

        GameObject obj;
        if (_pools[prefab].Count > 0)
        {
            obj = _pools[prefab].Dequeue();
        }
        else
        {
            obj = Instantiate(prefab, transform);
        }

        obj.SetActive(true);
        return obj;
    }

    /// <summary>
    /// 将对象返回到池
    /// </summary>
    public void ReturnObject(GameObject prefab, GameObject obj)
    {
        obj.SetActive(false);
        _pools[prefab].Enqueue(obj);
    }

    /// <summary>
    /// 清空所有池
    /// </summary>
    public void ClearAllPools()
    {
        foreach (var pool in _pools.Values)
        {
            foreach (var obj in pool)
            {
                Destroy(obj);
            }
            pool.Clear();
        }
    }
}
