using DG.Tweening;
using UnityEngine;

/// <summary>
/// tweens scale to target and snaps back to zero on complete
/// </summary>
public class AnimateScale : MonoBehaviour
{
    public float duration;
    public float scale;
    public Ease ease;

    public void Animate()
    {
        transform.DOScale(scale, duration).SetEase(ease).OnComplete(
            () => transform.localScale = Vector3.zero);
    }
}