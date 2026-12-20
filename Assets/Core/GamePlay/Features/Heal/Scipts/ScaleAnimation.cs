using System;
using System.Linq;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

public class ScaleAnimation : MonoBehaviour
{
    public AnimationCurve scaleCurve;

    private float t;
    private float maxT;

    private void Awake()
    {
        if (scaleCurve != null && scaleCurve.length > 0)
        {
            maxT = scaleCurve.keys[scaleCurve.length - 1].time;
        }
    }

    private void Update()
    {
        if (scaleCurve == null || maxT <= 0f) return;
        t = (t + Time.deltaTime) % maxT;
        transform.localScale = Vector3.one * scaleCurve.Evaluate(t);
    }
}