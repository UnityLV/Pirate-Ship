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

    public static void TransitionToScene(string sceneName)
    {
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
            return;
        }
        StartCoroutine(LoadScene(sceneName));
    }

    private IEnumerator LoadScene(string sceneName)
    {
        active = true;
        Scene fromScene = SceneManager.GetActiveScene();
        // 1. Additively load the Transition scene
        // This will bring up your loading screen or transition animation
        yield return SceneManager.LoadSceneAsync(TransitionSceneName, LoadSceneMode.Additive);

        // 6. Show the loading screen/UI
        // This is where you would display a loading bar or animation
        LoadingSceneGatesCloseAnimation.This.Play();
        // 2. Wait for a short moment
        // This gives the transition scene time to initialize
        yield return new WaitForSecondsRealtime(0.5f);

        //disable all object on scene before they will be destroyed
        foreach (GameObject obj in fromScene.GetRootGameObjects())
        {
            obj.SetActive(false);
        }
        // 3. Unload the current Lobby scene
        // It's important to do this after the transition scene is loaded
        yield return SceneManager.UnloadSceneAsync(fromScene);
        yield return new WaitForSecondsRealtime(0.1f);
        // 4. Start loading the Gameplay scene asynchronously
        // The "additive" mode allows it to load in the background
        AsyncOperation sceneLoad = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);

        // 5. Hide the scene as it loads
        // We do this to prevent flickering or objects appearing before the scene is ready
        sceneLoad.allowSceneActivation = false;

        float timeStartedAnimation = Time.time;
        float minLoadingTime = 1f; // Minimum time to show the loading screen

        // 7. Wait for the Gameplay scene to be fully loaded (but not yet active)
        while (sceneLoad.progress < 0.9f)
        {
            // You can update a loading bar here using gameplayLoadOperation.progress
            Debug.Log($"Loading progress: {sceneLoad.progress * 100}%");
            yield return null;
        }

        //wait min time if scene loaded to fast
        if (Time.time - timeStartedAnimation < minLoadingTime)
        {
            yield return new WaitForSecondsRealtime(minLoadingTime - (Time.time - timeStartedAnimation));
        }

        // 8. The scene is loaded, now allow it to become active
        sceneLoad.allowSceneActivation = true;

        // Wait for one frame to ensure the scene is fully activated
        yield return null;

        // 9. Now that the Gameplay scene is active, hide the loading screen
        LoadingSceneGatesOpenAnimation.This.Play();

        // 10. Wait for 1 second to allow any transition animations to finish
        yield return new WaitForSecondsRealtime(1f);

        // 11. Finally, unload the Transition scene
        yield return SceneManager.UnloadSceneAsync(TransitionSceneName);

        Debug.Log($"Scene transition complete: {fromScene} -> {sceneName}");
        Destroy(gameObject);
        active = false;
    }
}