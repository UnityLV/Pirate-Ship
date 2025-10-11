using System;
using UnityEngine;

public class OnAnyTouchSound : SoundBase
{
    private Vector2 touchDownPosition;


    private void OnEnable()
    {
        PlayOnScreenPosition(((RectTransform)(menuButton.transform)).localPosition);
    }

    private void Update()
    {
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began )
        {
            touchDownPosition = Input.GetTouch(0).position;
        }
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Ended && touchDownPosition ==  Input.GetTouch(0).position)
        {
            PlayOnScreenPosition(Input.GetTouch(0).deltaPosition);
        }
    }

    private void OnDisable()
    {
        PlayOnScreenPosition(((RectTransform)(menuButton.transform)).localPosition);
    }
}