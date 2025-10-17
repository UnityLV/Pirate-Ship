using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using Object = UnityEngine.Object;


public static class AutoPool
{
    private static Dictionary<Poolable, ObjectPool> pools = new();

    public static Poolable InstantiateFromPool(this Poolable prefab, Vector3 position)
    {
        if (pools.TryGetValue(prefab, out ObjectPool pool))
        {
            return pool.Get(position);
        }

        return (pools[prefab] = new ObjectPool(prefab)).Get(position);
    }


    public static void Dispose()
    {
        foreach (var pool in pools)
        {
            pool.Value.Dispose();
        }

        pools = new();
    }
}

public class ObjectPool : IDisposable
{
    public ObjectPool<Poolable> pool;
    private GameObject poolParent;

    public ObjectPool(Poolable prefab)
    {
        poolParent = new GameObject($"Pool of {prefab.gameObject.name}'s");
        pool = new ObjectPool<Poolable>(() =>
        {
            var result = Object.Instantiate(prefab, new Vector3(999, 999), Quaternion.identity, poolParent.transform);
            result.returnMe += poolable => pool.Release(poolable);

            return result;
        }, actionOnDestroy: p =>
        {
            if (p == null)
            {
                return;
            }

            Object.Destroy(p.gameObject);
        }, collectionCheck: false);
    }

    public Poolable Get(Vector3 position)
    {
        var item = pool.Get();
        item.transform.position = position;

        item.gameObject.SetActive(true);
        return item;
    }

    public void Dispose()
    {
        pool.Dispose();
    }
}