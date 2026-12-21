using Ami.BroAudio;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// slides left/right gate panels back to anchored origin using unscaled time
/// </summary>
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
    private Vector2 leftStartPos;
    private Vector2 rightStartPos;

    public static LoadingSceneGatesOpenAnimation This;

    private void Awake()
    {
        if (This == null)
        {
            This = this;
        }
        leftRect = left != null ? left.rectTransform : null;
        rightRect = right != null ? right.rectTransform : null;
    }

    [Button]
    public void Play()
    {
        if (leftRect != null) leftStartPos = leftRect.anchoredPosition;
        if (rightRect != null) rightStartPos = rightRect.anchoredPosition;
        t = 0;
        BroAudio.Play(1073741834);
    }

    private void Update()
    {
        if (t >= 1 || duration <= 0f || speedCurve == null)
        {
            return;
        }

        t = Mathf.Min(1f, t + Time.unscaledDeltaTime / duration);

        // Получаем значение из кривой анимации
        float curveValue = speedCurve.Evaluate(t);

        if (leftRect != null) leftRect.anchoredPosition = Vector2.LerpUnclamped(leftStartPos, Vector2.zero, curveValue);
        if (rightRect != null) rightRect.anchoredPosition = Vector2.LerpUnclamped(rightStartPos, Vector2.zero, curveValue);
    }

    private void OnDestroy()
    {
        if (This == this)
        {
            This = null;
        }
    }
}