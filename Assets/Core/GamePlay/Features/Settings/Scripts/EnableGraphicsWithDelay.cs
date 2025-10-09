using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class EnableGraphicsWithDelay : MonoBehaviour
{
    private Graphic[] allGraphics;

    private void Awake()
    {
        allGraphics = GetComponentsInChildren<Graphic>();
        foreach (var graphic in allGraphics)
        {
            graphic.enabled = false;
        }
    }

    private async void OnEnable()
    {
        try
        {
            foreach (var graphic in allGraphics)
            {
                graphic.enabled = false;
            }
            await UniTask.DelayFrame(10);
            if (enabled)
            {
                foreach (var graphic in allGraphics)
                {
                    graphic.enabled = true;
                }
            }
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
    }

    private void OnDisable()
    {
        foreach (var graphic in allGraphics)
        {
            graphic.enabled = false;
        }
    }
}
