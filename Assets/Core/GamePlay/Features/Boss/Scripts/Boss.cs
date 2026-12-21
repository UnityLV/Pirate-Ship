using UnityEngine;

/// <summary>
/// marks active boss and tracks it in static Current
/// </summary>
public class Boss : MonoBehaviour
{
    private VisibleCheck check;
    public bool IsVisible => check.isVisible;
    public static Boss Current;

    private void Awake()
    {
        check = GetComponentInChildren<VisibleCheck>();
        Current = this;
    }

    // guard so an older boss being destroyed doesn't clear a newer one
    private void OnDestroy()
    {
        if (Current == this)
        {
            Current = null;
        }
    }
}