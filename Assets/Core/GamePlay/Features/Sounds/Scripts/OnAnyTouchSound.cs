using System;
using UnityEngine;
using UnityEngine.InputSystem;
using TouchPhase = UnityEngine.TouchPhase;

public class OnAnyTouchSound : SoundBase
{
    private Vector2 touchDownPosition;


    private void OnEnable()
    {
        PlayOnScreenPosition(((RectTransform)(menuButton.transform)).localPosition);
    }

    private void Update()
    {

        if (Touchscreen.current != null && Touchscreen.current.touches.Count > 0)
        {
            // Проверяем phase первого касания
            var touch = Touchscreen.current.touches[0];

            if (touch.phase.value == UnityEngine.InputSystem.TouchPhase.Ended && touch.startPosition == touch.position)
            {
                PlayOnScreenPosition(new Vector2(touch.position.x.value,touch.position.y.value));
            }
        }

    }

    private void OnDisable()
    {
        PlayOnScreenPosition(((RectTransform)(menuButton.transform)).localPosition);
    }
}