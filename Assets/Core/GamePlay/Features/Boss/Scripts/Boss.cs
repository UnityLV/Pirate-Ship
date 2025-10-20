using UnityEngine;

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

    private void OnDestroy()
    {
        if (Current == this)
        {
            Current = null;
        }
    }
}