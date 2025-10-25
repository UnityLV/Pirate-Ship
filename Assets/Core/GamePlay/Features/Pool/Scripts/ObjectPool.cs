using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using Object = UnityEngine.Object;


public static class AutoPool
{
    private static Dictionary<Poolable, ObjectPool> pools = new();
    private static Transform defaultPoolParent;

    public static Poolable InstantiateFromPool(this Poolable prefab, Vector3 position)
    {
        if (pools.TryGetValue(prefab, out ObjectPool pool))
        {
            return pool.Get(position);
        }

        return (pools[prefab] = new ObjectPool(prefab, defaultPoolParent.gameObject)).Get(position);
    }

    public static void InitPool(this Poolable prefab, Transform parent)
    {
        pools[prefab] = new ObjectPool(prefab, parent.gameObject);
    }

    public static void Preheat(this Poolable prefab, int count)
    {
        Poolable[] toReturn = new Poolable[count];

        for (int i = 0; i < toReturn.Length; i++)
        {
            toReturn[i] = prefab.InstantiateFromPool(Vector3.zero);
        }

        for (int i = 0; i < toReturn.Length; i++)
        {
            toReturn[i].ReturnToPool();
        }
    }

    public static void SetDefaultPoolParen(Transform parent)
    {
        defaultPoolParent = parent;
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

    public ObjectPool(Poolable prefab, GameObject parentForParent = null)
    {
        var parent = new GameObject($"Pool of {prefab.gameObject.name}'s");
        parent.transform.SetParent(parentForParent?.transform, false);
        pool = new ObjectPool<Poolable>(() =>
        {
            Poolable result = Object.Instantiate(prefab, new Vector3(999, 999), Quaternion.identity, parent.transform);
            result.returnMe += poolable => pool.Release(poolable);

            if (result == null)
            {
                throw new NullReferenceException("В ПРОЦЕССЕ ОСОЗНАНИЯ КАК ЭТО ВОЗМОЖНО");
            }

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
        Poolable item = pool.Get();
        if (item == null)
        {
            throw new NullReferenceException("В ПРОЦЕССЕ ОСОЗНАНИЯ КАК ЭТО ВОЗМОЖНО");
        }

        item.transform.position = position;
        item.gameObject.SetActive(true);
        return item;
    }

    public void Dispose()
    {
        pool.Dispose();
    }
}