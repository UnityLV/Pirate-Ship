using UnityEngine;

public class CoinDropOnDisable : CoinDropSource
{
    private static bool isQuitting;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        isQuitting = false;
        Application.quitting -= OnAppQuitting;
        Application.quitting += OnAppQuitting;
    }

    private static void OnAppQuitting() => isQuitting = true;

    public void OnDisable()
    {
        if (isQuitting || !gameObject.scene.isLoaded) return;
        Drop();
    }
}