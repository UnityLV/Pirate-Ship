using System;
using DG.Tweening;
using UnityEngine;

public class PlayerSizeAnimation : MonoBehaviour
{
    private Sequence current;
    private void OnEnable()
    {
        playerRotation.changeDirection += PlayerRotationOnchangeDirection;
    }

    private void OnDisable()
    {
        playerRotation.changeDirection -= PlayerRotationOnchangeDirection;
    }

    private void PlayerRotationOnchangeDirection()
    {
        if (current != null)
        {
            current.Kill();
        }

        Vector3 scaleBefore = player.transform.localScale;
        current = DOTween.Sequence();
        current.Append(player.DOScale(scaleBefore * 1.3f , 0.2f));
        current.Append(player.DOScale(scaleBefore, 0.2f));
        current.OnComplete(() => current = null);
    }
}