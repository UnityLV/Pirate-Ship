using System;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

public class LoadingSceneGatesOpenAnimation : MonoBehaviour
{
    public Image left;
    public Image right;

    // Новая переменная для кривой анимации
    public AnimationCurve speedCurve;

    public float duration = 1f;
    private float t = 1;

    private RectTransform leftRect;

    private RectTransform rightRect;

    public static LoadingSceneGatesOpenAnimation This;

    private void Awake()
    {
        This = this;
        leftRect = left.GetComponent<RectTransform>();
        rightRect = right.GetComponent<RectTransform>();
    }

    [Button]
    public void Play()
    {
        t = 0;
    }

    private void Update()
    {
        if (t >= 1)
        {
            return;
        }

        t += Time.deltaTime / duration;

        // Получаем значение из кривой анимации
        float curveValue = speedCurve.Evaluate(t);

        leftRect.localPosition = Vector2.Lerp(leftRect.anchoredPosition, LoadingSceneGatesCloseAnimation.leftStartPos,
            curveValue);
        rightRect.localPosition = Vector2.Lerp(rightRect.anchoredPosition,
            LoadingSceneGatesCloseAnimation.rightStartPos, curveValue);
    }

    private void OnDestroy()
    {
        This = null;
    }
}