using UnityEngine;
using UnityEngine.Events;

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
        Current = null;
    }
}