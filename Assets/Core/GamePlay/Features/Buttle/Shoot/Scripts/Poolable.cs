using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

[DisallowMultipleComponent]
public class Poolable : MonoBehaviour
{
    public event Action<Poolable> returnMe;
    private readonly List<Component> cachedComponents = new(5);
    private int _lifetimeVersion;

    private void OnDisable()
    {
        CancelInvoke();
        returnMe?.Invoke(this);
    }

    public Poolable LifeTime(float seconds = 10)
    {
        var currentVersion = ++_lifetimeVersion; // инкрементируем ДО запуска
        LifeTimeAsync(seconds, currentVersion).Forget();
        return this;
    }

    private async UniTaskVoid LifeTimeAsync(float seconds, int version)
    {
        Debug.LogError("Wait for dead");
        await UniTask.Delay(TimeSpan.FromSeconds(seconds));

#if UNITY_EDITOR
        if (Application.isPlaying == false)
        {
            return;
        }
#endif
        // проверяем, что это всё ещё актуальная версия
        if (_lifetimeVersion == version)
        {
            ReturnToPool();
        }
    }

    public void ReturnToPool()
    {
        _lifetimeVersion++; // инвалидируем все старые таймеры
        gameObject.SetActive(false);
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
        for (int i = 0; i < cachedComponents.Count; i++)
        {
            if (cachedComponents[i].GetType() == targetType)
            {
                return (T)cachedComponents[i];
            }
        }

        Debug.Log("find new");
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