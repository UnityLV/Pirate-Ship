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
        maxT = scaleCurve.keys.Last().time;
    }

    private void Update()
    {
        t %= maxT;
        transform.localScale = Vector3.one * scaleCurve.Evaluate(t += Time.deltaTime);
    }
}