using System;
using System.Collections.Generic;
using Core.GamePlay.Features.Tools.Scripts;
using UnityEngine;

/// <summary>
/// marks a pooled prefab; auto-returns on disable during active gameplay and caches component lookups
/// </summary>
[DisallowMultipleComponent]
public class Poolable : MonoBehaviour
{
    public Component[] cache;
    public bool spawnInCanvas;
    public event Action<Poolable> returnMe;
    internal bool IsInPool { get; set; }
    private readonly List<Component> cachedComponents = new();

    private void OnDisable()
    {
        // Only return to pool when this object itself was deactivated during active gameplay.
        if (!gameObject.activeSelf && !IsInPool && this.IsAliveInGameplay())
        {
            returnMe?.Invoke(this);
        }
    }

    public void ReturnToPool()
    {
        this.Disable();
    }

    /// <summary>
    /// Returns a cached component reference (falls back to GetComponentInChildren on miss).
    /// </summary>
    public T GetComponentCached<T>() where T : Component
    {
        if (cache != null)
        {
            for (int i = 0; i < cache.Length; i++)
            {
                if (cache[i] != null && cache[i] is T cached)
                {
                    return cached;
                }
            }
        }

        for (int i = cachedComponents.Count - 1; i >= 0; i--)
        {
            if (cachedComponents[i] == null)
            {
                cachedComponents.RemoveAt(i);
                continue;
            }

            if (cachedComponents[i] is T cached)
            {
                return cached;
            }
        }

        var component = GetComponentInChildren<T>();
        if (component == null)
        {
            Debug.LogError($"{gameObject.name} No component of type {typeof(T).FullName}");
            return null;
        }

        cachedComponents.Add(component);
        return component;
    }
}