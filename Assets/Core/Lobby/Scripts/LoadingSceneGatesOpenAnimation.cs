using Ami.BroAudio;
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
        BroAudio.Play(1073741834);
    }

    private void Update()
    {
        if (t >= 1)
        {
            return;
        }

        t += Time.unscaledDeltaTime  / duration;

        // Получаем значение из кривой анимации
        float curveValue = speedCurve.Evaluate(t);

        leftRect.anchoredPosition = Vector2.Lerp(leftRect.anchoredPosition, Vector2.zero, curveValue);
        rightRect.anchoredPosition = Vector2.Lerp(rightRect.anchoredPosition, Vector2.zero, curveValue);
    }

    private void OnDestroy()
    {
        This = null;
    }
}