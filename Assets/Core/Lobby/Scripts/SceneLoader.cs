using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    // Define the names of your scenes
    public const string LobbySceneName = "Lobby";
    public const string GameplaySceneName = "GamePlay";

    private const string TransitionSceneName = "Transition";
    private static bool active = false;
    public void TransitionToSceneComponent(string sceneName)
    {
        SceneLoader.TransitionToScene(sceneName);
    }

    public static void ToGameTransition()
    {
        TransitionToScene(GameplaySceneName);
    }

    public static void ToLobbyTransition()
    {
        TransitionToScene(LobbySceneName);

    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        active = false;
    }

    public static void TransitionToScene(string sceneName)
    {
        if (active)
        {
            return;
        }

        GameObject transitionObject = new GameObject("Scene Transition");
        DontDestroyOnLoad(transitionObject);
        SceneLoader loader = transitionObject.AddComponent<SceneLoader>();
        loader.StartTransition(sceneName);
    }

    // Call this method to start the scene transition
    private void StartTransition(string sceneName)
    {
        if (active)
        {
            Destroy(gameObject);
            return;
        }

        active = true;
        StartCoroutine(LoadScene(sceneName));
    }

    private IEnumerator LoadScene(string sceneName)
    {
        try
        {
            Scene fromScene = SceneManager.GetActiveScene();
            string fromSceneName = fromScene.name;

            // 1. Additively load the Transition scene
            yield return SceneManager.LoadSceneAsync(TransitionSceneName, LoadSceneMode.Additive);

            // 2. Show the loading screen/UI
            LoadingSceneGatesCloseAnimation.This?.Play();
            yield return new WaitForSecondsRealtime(0.5f);

            // 3. Notify scene listeners before unloading, then unload the previous scene
            Event.BeforeSceneUnload?.Invoke(fromScene);
            yield return SceneManager.UnloadSceneAsync(fromScene);
            yield return new WaitForSecondsRealtime(0.1f);

            // 4. Start loading the target scene asynchronously
            AsyncOperation sceneLoad = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
            if (sceneLoad == null)
            {
                Debug.LogError($"{nameof(SceneLoader)}: failed to start loading scene '{sceneName}'.");
                yield break;
            }

            sceneLoad.allowSceneActivation = false;

            float timeStartedAnimation = Time.unscaledTime;
            float minLoadingTime = 1f; // Minimum time to show the loading screen

            while (sceneLoad.progress < 0.9f)
            {
                yield return null;
            }

            float elapsed = Time.unscaledTime - timeStartedAnimation;
            if (elapsed < minLoadingTime)
            {
                yield return new WaitForSecondsRealtime(minLoadingTime - elapsed);
            }

            sceneLoad.allowSceneActivation = true;
            while (!sceneLoad.isDone)
            {
                yield return null;
            }

            Scene targetScene = SceneManager.GetSceneByName(sceneName);
            if (targetScene.IsValid() && targetScene.isLoaded)
            {
                SceneManager.SetActiveScene(targetScene);
            }

            // 5. Hide the loading screen
            LoadingSceneGatesOpenAnimation.This?.Play();
            yield return new WaitForSecondsRealtime(1f);

            // 6. Unload the Transition scene
            yield return SceneManager.UnloadSceneAsync(TransitionSceneName);

            Debug.Log($"Scene transition complete: {fromSceneName} -> {sceneName}");
        }
        finally
        {
            active = false;
            Destroy(gameObject);
        }
    }
}