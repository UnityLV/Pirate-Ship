using System;
using DG.Tweening;
using UnityEngine;

public class PlayerSizeAnimation : MonoBehaviour
{
    private Sequence current;
    private void OnEnable()
    {
        GameEventBus.PlayerChangeDirection += PlayerRotationOnchangeDirection;
    }

    private void OnDisable()
    {
        GameEventBus.PlayerChangeDirection -= PlayerRotationOnchangeDirection;
    }

    private void PlayerRotationOnchangeDirection()
    {
        if (current != null)
        {
            current.Kill();
        }

        Vector3 scaleBefore = player.transform.localScale;
        current = DOTween.Sequence();
        current.Append(player.DOScale(scaleBefore * 1.2f , 0.2f));
        current.Append(player.DOScale(scaleBefore, 0.2f));
        current.OnComplete(() => current = null);
    }
}