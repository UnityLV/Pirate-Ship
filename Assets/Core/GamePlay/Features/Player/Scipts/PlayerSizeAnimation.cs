using DG.Tweening;
using UnityEngine;

/// <summary>
/// subtle scale pop when the player reverses horizontal direction
/// </summary>
public class PlayerSizeAnimation : MonoBehaviour
{
    private Sequence current;
    private float baseScaleMag = 1f;

    private void OnEnable()
    {
        Event.PlayerChangeDirection += PlayerRotationOnchangeDirection;
    }

    private void OnDisable()
    {
        Event.PlayerChangeDirection -= PlayerRotationOnchangeDirection;
        if (current != null)
        {
            current.Kill();
            current = null;
        }
    }

    private void PlayerRotationOnchangeDirection()
    {
        if (player == null) return;
        if (current != null)
        {
            current.Kill();
        }
        else
        {
            baseScaleMag = Mathf.Abs(player.transform.localScale.y);
            if (baseScaleMag <= 0f) baseScaleMag = 1f;
        }

        float scaleFactor = 1f;
        current = DOTween.Sequence().SetLink(gameObject);
        current.Append(DOTween.To(() => scaleFactor, v =>
        {
            scaleFactor = v;
            ApplyScale(v);
        }, 1.1f, 0.2f));
        current.Append(DOTween.To(() => scaleFactor, v =>
        {
            scaleFactor = v;
            ApplyScale(v);
        }, 1f, 0.2f));
        current.OnComplete(() =>
        {
            ApplyScale(1f);
            current = null;
        });
    }

    private void ApplyScale(float factor)
    {
        if (player == null) return;
        float sign = player.transform.localScale.x < 0f ? -1f : 1f;
        float mag = baseScaleMag * factor;
        player.transform.localScale = new Vector3(sign * mag, mag, player.transform.localScale.z);
    }
}