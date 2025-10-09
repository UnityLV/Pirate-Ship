using System;
using DG.Tweening;
using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class EnableDisableByShrink : MonoBehaviour
{
    //shrink to height 0 and disable and set height to prev value
    private Vector2 defaultSize;

    private void Awake()
    {
        defaultSize = GetComponent<RectTransform>().sizeDelta;
    }

    public void Do(bool enable)
    {
        if (enable)
        {
            Enable();
        }
        else
        {
            Shrink();
        }
    }

    private void Shrink()
    {
        transform.DOKill();
        GetComponent<RectTransform>().DOSizeDelta(Vector2.Scale(Vector2.right, defaultSize), 0.1f);
    }

    private void Enable()
    {
        transform.DOKill();
        GetComponent<RectTransform>().DOSizeDelta(defaultSize, 0.1f);

    }
}
