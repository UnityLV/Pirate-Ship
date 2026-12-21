using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using Object = UnityEngine.Object;


/// <summary>
/// static facade creating one ObjectPool per prefab lazily and returning instances on disable
/// </summary>
public static class AutoPool
{
    private static Dictionary<Poolable, ObjectPool> pools = new();
    private static Transform defaultPoolParent;
    private static Transform canvasPoolParent;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        Dispose();
    }

    public static Poolable InstantiateFromPool(this Poolable prefab, Vector3 position)
    {
        if (prefab == null) return null;

        if (pools.TryGetValue(prefab, out ObjectPool pool))
        {
            if (pool != null && pool.IsValid)
            {
                return pool.Get(position);
            }

            pool?.Dispose();
            pools.Remove(prefab);
        }

        return (pools[prefab] = new ObjectPool(prefab, GetDefaultParentFor(prefab))).Get(position);
    }

    public static void InitPool(this Poolable prefab, Transform parent)
    {
        if (prefab == null) return;

        if (pools.TryGetValue(prefab, out ObjectPool existing))
        {
            existing?.Dispose();
        }

        pools[prefab] = new ObjectPool(prefab, parent != null ? parent.gameObject : null);
    }

    public static void Preheat(this Poolable prefab, int count)
    {
        if (prefab == null || count <= 0) return;

        if (!pools.TryGetValue(prefab, out ObjectPool pool) || pool == null || !pool.IsValid)
        {
            pool?.Dispose();
            pool = new ObjectPool(prefab, GetDefaultParentFor(prefab));
            pools[prefab] = pool;
        }

        pool.Preheat(count);
    }

    public static void SetDefaultPoolParen(Transform parent)
    {
        defaultPoolParent = parent;
    }

    public static void SetCanvasPoolParent(Transform parent)
    {
        canvasPoolParent = parent;
    }

    private static GameObject GetDefaultParentFor(Poolable prefab)
    {
        if (prefab != null && prefab.spawnInCanvas)
        {
            if (canvasPoolParent != null)
            {
                return canvasPoolParent.gameObject;
            }

            Debug.LogWarning($"AutoPool: '{prefab.name}' has spawnInCanvas enabled, but no canvas pool parent is registered.");
        }

        return defaultPoolParent != null ? defaultPoolParent.gameObject : null;
    }

    public static void Dispose()
    {
        foreach (var pool in pools)
        {
            pool.Value?.Dispose();
        }

        pools = new();
        defaultPoolParent = null;
        canvasPoolParent = null;
    }
}

/// <summary>
/// Unity ObjectPool wrapper that stages new instances inactive before activating them at spawn position
/// </summary>
public class ObjectPool : IDisposable
{
    public ObjectPool<Poolable> pool;
    private readonly GameObject parent;
    private readonly GameObject spawnStaging;
    private readonly Poolable prefab;
    private bool disposed;

    public bool IsValid => !disposed && prefab != null && parent != null && spawnStaging != null;

    public ObjectPool(Poolable prefab, GameObject parentForParent = null)
    {
        this.prefab = prefab;
        parent = new GameObject($"Pool of {prefab.gameObject.name}'s");
        parent.transform.SetParent(parentForParent != null ? parentForParent.transform : null, false);
        spawnStaging = new GameObject("_Staging");
        spawnStaging.SetActive(false);
        spawnStaging.transform.SetParent(parent.transform, false);
        pool = new ObjectPool<Poolable>(CreateInstance, actionOnGet: p =>
        {
            if (p != null)
            {
                p.IsInPool = false;
            }
        }, actionOnRelease: p =>
        {
            if (p != null)
            {
                p.IsInPool = true;
            }
        }, actionOnDestroy: p =>
        {
            if (p == null)
            {
                return;
            }

            p.returnMe -= ReleaseFromCallback;
            Object.Destroy(p.gameObject);
        }, collectionCheck: false);
    }

    private Poolable CreateInstance()
    {
        if (!IsValid)
        {
            return null;
        }

        // Instantiate under a permanently inactive staging child so Awake/OnEnable never fire
        // AND already-active pooled siblings under `parent` are never disturbed.
        Poolable result = Object.Instantiate(prefab, Vector3.zero, Quaternion.identity, spawnStaging.transform);
        if (result != null)
        {
            result.gameObject.SetActive(false);
            result.transform.SetParent(parent.transform, false);
            result.returnMe += ReleaseFromCallback;
        }
        return result;
    }

    private void ReleaseFromCallback(Poolable poolable)
    {
        if (disposed || poolable == null || poolable.IsInPool)
        {
            return;
        }

        pool.Release(poolable);
    }

    public void Preheat(int count)
    {
        if (!IsValid || count <= 0) return;

        Poolable[] created = new Poolable[count];
        for (int i = 0; i < count; i++)
        {
            created[i] = CreateInstance();
            if (created[i] != null)
            {
                created[i].IsInPool = false;
            }
        }

        for (int i = 0; i < count; i++)
        {
            if (created[i] != null)
            {
                pool.Release(created[i]);
            }
        }
    }

    public Poolable Get(Vector3 position)
    {
        if (!IsValid) return null;

        Poolable item = null;
        while (item == null)
        {
            if (!IsValid) return null;
            bool hadInactive = pool.CountInactive > 0;
            item = pool.Get();
            if (item == null && !hadInactive) return null;
        }

        item.transform.position = position;
        item.gameObject.SetActive(true);
        return item;
    }

    public void Dispose()
    {
        if (disposed) return;
        disposed = true;
        pool?.Dispose();
    }
}