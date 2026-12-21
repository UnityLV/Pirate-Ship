using Ami.BroAudio;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// slides left/right gate panels to center using unscaled time during scene load
/// </summary>
public class LoadingSceneGatesCloseAnimation : MonoBehaviour
{
    public Image left;
    public Image right;
    
    // Новая переменная для кривой анимации
    public AnimationCurve speedCurve; 
    
    public float duration = 1f;
    private float t = 1;

    private RectTransform leftRect;
    public Vector3 leftStartPos;

    private RectTransform rightRect;
    public Vector3 rightStartPos;
    private bool startPosCaptured;

    public static LoadingSceneGatesCloseAnimation This;

    private void Awake()
    {
        if (This == null)
        {
            This = this;
        }
        leftRect = left != null ? left.rectTransform : null;
        rightRect = right != null ? right.rectTransform : null;
        CaptureStartPos();
    }

    private void CaptureStartPos()
    {
        if (startPosCaptured) return;
        if (leftRect != null) leftStartPos = leftRect.localPosition;
        if (rightRect != null) rightStartPos = rightRect.localPosition;
        startPosCaptured = true;
    }

    [Button]
    public void Play()
    {
        CaptureStartPos();
        t = 0;
        BroAudio.Play(1073741833);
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

        if (leftRect != null)
        {
            Vector3 target = new Vector3(0f, 0f, leftStartPos.z);
            leftRect.localPosition = Vector3.LerpUnclamped(leftStartPos, target, curveValue);
        }
        if (rightRect != null)
        {
            Vector3 target = new Vector3(0f, 0f, rightStartPos.z);
            rightRect.localPosition = Vector3.LerpUnclamped(rightStartPos, target, curveValue);
        }
    }

    private void OnDestroy()
    {
        if (This == this)
        {
            This = null;
        }
    }
}