using System;
using System.Collections.Generic;
using Core.GamePlay.Features.Tools.Scripts;
using UnityEngine;

[DisallowMultipleComponent]
public class Poolable : MonoBehaviour
{
    public Component[] cache;
    public event Action<Poolable> returnMe;
    private readonly List<Component> cachedComponents = new();
    

    private void OnDisable()
    {
        returnMe?.Invoke(this);
    }

    public void ReturnToPool()
    {
        this.Disable();
    }

    /// <summary>
    /// local get component without allocation
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public T GetComponentCached<T>() where T : Component
    {
        Type targetType = typeof(T);

        // Линейный поиск
        for (int i = 0; i < cache.Length; i++)
        {
            if (cache[i].GetType() == targetType)
            {
                return (T)cache[i];
            }
        }
        
        for (int i = 0; i < cachedComponents.Count; i++)
        {
            if (cachedComponents[i].GetType() == targetType)
            {
                return (T)cachedComponents[i];
            }
        }

        var component = GetComponentInChildren<T>();
        if (component == null)
        {
            Debug.LogError($"{gameObject.name} No component of type {targetType.FullName}");
            return null;
        }

        cachedComponents.Add(component);
        return component;
    }
}