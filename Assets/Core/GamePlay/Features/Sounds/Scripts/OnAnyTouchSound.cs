using UnityEngine;
using UnityEngine.InputSystem;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

/// <summary>
/// plays sound on short taps (drift <= 10px) and at the menu button on enable/disable
/// </summary>
public class OnAnyTouchSound : SoundBase
{
    private const float MaxTapDriftSqr = 100f;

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
        if (!this.IsAliveInGameplay()) return;
        PlayMenuButtonSound();
    }

    private void PlayMenuButtonSound()
    {
        if (menuButton == null) return;
        Vector3 screenPos = RectTransformUtility.WorldToScreenPoint(Camera.main, menuButton.transform.position);
        PlayOnScreenPosition(screenPos);
    }
}