using System;
using DG.Tweening;
using UnityEngine;

public class PlayerSizeAnimation : MonoBehaviour
{
    private Sequence current;
    private void OnEnable()
    {
        Event.PlayerChangeDirection += PlayerRotationOnchangeDirection;
    }

    private void OnDisable()
    {
        Event.PlayerChangeDirection -= PlayerRotationOnchangeDirection;
    }

    private void PlayerRotationOnchangeDirection()
    {
        if (current != null)
        {
            current.Kill();
        }

        Vector3 scaleBefore = player.transform.localScale;
        current = DOTween.Sequence();
        current.Append(player.DOScale(scaleBefore * 1.1f , 0.2f));
        current.Append(player.DOScale(scaleBefore, 0.2f));
        current.OnComplete(() => current = null);
    }
}