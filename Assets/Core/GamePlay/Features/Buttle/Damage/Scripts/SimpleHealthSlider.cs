using UnityEngine;

/// <summary>
/// world-space sprite health bar anchored at the left edge
/// </summary>
public class SimpleHealthSlider : MonoBehaviour
{
    public SpriteRenderer foreground;

    public float value;
    [SerializeField] private float smoothSpeed = 10f;

    private float targetValue = 1f;
    private float displayedValue = 1f;

    private void OnValidate()
    {
        //SetHealth(value);
    }

    private void Awake()
    {
        SetHealth(1f, instant: true);
    }

    private void Update()
    {
        if (foreground == null || Mathf.Approximately(displayedValue, targetValue))
        {
            return;
        }

        displayedValue = Mathf.MoveTowards(displayedValue, targetValue, smoothSpeed * Time.deltaTime);
        ApplyVisual(displayedValue);
    }

    public void SetHealth(float value)
    {
        SetHealth(value, instant: false);
    }

    public void SetHealth(float value, bool instant)
    {
        this.value = Mathf.Clamp01(value);
        targetValue = this.value;
        if (instant)
        {
            displayedValue = targetValue;
            ApplyVisual(displayedValue);
        }
    }

    // shifts x by half the lost width so the left edge stays pinned
    private void ApplyVisual(float normalized)
    {
        if (foreground == null) return;
        Vector3 newScale = new Vector3(normalized, 1, 1);
        Vector3 newLocalPosition = new Vector3(Mathf.Lerp(-0.5f, 0, normalized), 0, 0);
        foreground.transform.localScale = newScale;
        foreground.transform.localPosition = newLocalPosition;
    }
}