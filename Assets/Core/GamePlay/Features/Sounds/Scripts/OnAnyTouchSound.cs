using UnityEngine;
using UnityEngine.InputSystem;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

public class OnAnyTouchSound : SoundBase
{
    private static bool _isQuitting;
    private const float MaxTapDriftSqr = 100f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        _isQuitting = false;
        Application.quitting -= OnQuitting;
        Application.quitting += OnQuitting;
    }

    private static void OnQuitting() => _isQuitting = true;

    private void OnEnable()
    {
        PlayMenuButtonSound();
    }

    private void Update()
    {
        var touchscreen = Touchscreen.current;
        if (touchscreen == null) return;

        var touches = touchscreen.touches;
        for (int i = 0; i < touches.Count; i++)
        {
            var touch = touches[i];
            if (touch.phase.value == TouchPhase.Ended &&
                (touch.position.value - touch.startPosition.value).sqrMagnitude <= MaxTapDriftSqr)
            {
                PlayOnScreenPosition(touch.position.value);
            }
        }
    }

    private void OnDisable()
    {
        if (_isQuitting || !gameObject.scene.isLoaded) return;
        PlayMenuButtonSound();
    }

    private void PlayMenuButtonSound()
    {
        if (menuButton == null) return;
        Vector3 screenPos = RectTransformUtility.WorldToScreenPoint(Camera.main, menuButton.transform.position);
        PlayOnScreenPosition(screenPos);
    }
}