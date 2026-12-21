using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Single source of truth for distinguishing active-gameplay disables from
/// scene unloads and application quit / Play Mode stop.
/// </summary>
public static class AppLifecycle
{
    public static bool IsQuitting { get; private set; }
    private static readonly HashSet<Scene> UnloadingScenes = new();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Init()
    {
        IsQuitting = false;
        UnloadingScenes.Clear();

        Application.quitting -= OnQuitting;
        Application.quitting += OnQuitting;

        Event.BeforeSceneUnload -= OnSceneUnloading;
        Event.BeforeSceneUnload += OnSceneUnloading;

        SceneManager.sceneUnloaded -= OnSceneUnloaded;
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

    private static void OnQuitting() => IsQuitting = true;

    private static void OnSceneUnloading(Scene scene)
    {
        UnloadingScenes.Add(scene);
    }

    private static void OnSceneUnloaded(Scene scene)
    {
        UnloadingScenes.Remove(scene);
    }

    public static bool IsSceneUnloading(Scene scene) => UnloadingScenes.Contains(scene);

    public static bool IsAliveInGameplay(this Component component)
    {
        if (component == null || IsQuitting)
        {
            return false;
        }

        Scene scene = component.gameObject.scene;
        return scene.isLoaded && !UnloadingScenes.Contains(scene);
    }
}
