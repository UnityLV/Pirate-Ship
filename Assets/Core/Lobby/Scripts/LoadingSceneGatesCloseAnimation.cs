using System;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

public class LoadingSceneGatesCloseAnimation : MonoBehaviour
{
    public Image left;
    public Image right;
    
    // Новая переменная для кривой анимации
    public AnimationCurve speedCurve; 
    
    public float duration = 1f;
    private float t = 1;

    private RectTransform leftRect;
    public static Vector3 leftStartPos;
    
    private RectTransform rightRect;
    public static  Vector3 rightStartPos;

    public static LoadingSceneGatesCloseAnimation This;

    private void Awake()
    {
        This = this;
        leftRect = left.GetComponent<RectTransform>();
        rightRect = right.GetComponent<RectTransform>();
    }

    private void Start()
    {
        leftStartPos = leftRect.localPosition;
        rightStartPos = rightRect.localPosition;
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

        leftRect.localPosition = Vector2.Lerp(leftStartPos, Vector2.zero, curveValue);
        rightRect.localPosition = Vector2.Lerp(rightStartPos, Vector2.zero, curveValue);
    }

    private void OnDestroy()
    {
        This = null;
    }
}