using DG.Tweening;
using UnityEngine;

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