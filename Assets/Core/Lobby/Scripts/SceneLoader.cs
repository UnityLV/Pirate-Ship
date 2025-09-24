using System.Collections;
using Sirenix.OdinInspector.Editor.Validation;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

public class SceneLoader : MonoBehaviour
{
    // Define the names of your scenes
    private const string LobbySceneName = "Lobby";
    private const string TransitionSceneName = "LoadingScene";
    private const string GameplaySceneName = "GamePlay";


    // Call this method to start the scene transition
    public void StartTransition()
    {
        DontDestroyOnLoad(gameObject);
        StartCoroutine(LoadGameplayScene());
    }

    private IEnumerator LoadGameplayScene()
    {
        // 1. Additively load the Transition scene
        // This will bring up your loading screen or transition animation
        yield return SceneManager.LoadSceneAsync(TransitionSceneName, LoadSceneMode.Additive);

        // 6. Show the loading screen/UI
        // This is where you would display a loading bar or animation
        LoadingSceneGatesCloseAnimation.This.Play();
        // 2. Wait for a short moment
        // This gives the transition scene time to initialize
        yield return new WaitForSeconds(0.5f);

        // 3. Unload the current Lobby scene
        // It's important to do this after the transition scene is loaded
        yield return SceneManager.UnloadSceneAsync(LobbySceneName);

        // 4. Start loading the Gameplay scene asynchronously
        // The "additive" mode allows it to load in the background
        AsyncOperation gameplayLoadOperation = SceneManager.LoadSceneAsync(GameplaySceneName, LoadSceneMode.Additive);
        
        // 5. Hide the scene as it loads
        // We do this to prevent flickering or objects appearing before the scene is ready
        gameplayLoadOperation.allowSceneActivation = false;
        
        float timeStartedAnimation = Time.time;
        float minLoadingTime = 2f; // Minimum time to show the loading screen
        
        // 7. Wait for the Gameplay scene to be fully loaded (but not yet active)
        while (gameplayLoadOperation.progress < 0.9f)
        {
            // You can update a loading bar here using gameplayLoadOperation.progress
            Debug.Log($"Loading progress: {gameplayLoadOperation.progress * 100}%");
            yield return null;
        }

        if (Time.time - timeStartedAnimation < minLoadingTime)
        {
            yield return new WaitForSeconds(minLoadingTime - (Time.time - timeStartedAnimation));
        }

        // 8. The scene is loaded, now allow it to become active
        gameplayLoadOperation.allowSceneActivation = true;

        // Wait for one frame to ensure the scene is fully activated
        yield return null;

        // 9. Now that the Gameplay scene is active, hide the loading screen
       LoadingSceneGatesOpenAnimation.This.Play();
        
        // 10. Wait for 1 second to allow any transition animations to finish
        yield return new WaitForSeconds(1f);

        // 11. Finally, unload the Transition scene
        yield return SceneManager.UnloadSceneAsync(TransitionSceneName);

        Debug.Log("Scene transition complete: Lobby -> Gameplay");
        Destroy(gameObject);
    }
}