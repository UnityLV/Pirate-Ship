using System;
using Sirenix.OdinInspector;
using Unity.VisualScripting;
using UnityEngine;

public class SimpleHealthSlider : MonoBehaviour
{
    public SpriteRenderer foreground;

    public float value;

    private void OnValidate()
    {
        //SetHealth(value);
    }

    private void Awake()
    {
        SetHealth(1);
    }

    public void SetHealth(float value)
    {
        Vector3 newScale = new Vector3(value, 1, 1);
        Vector3 newLocalPosition = new Vector3(Mathf.Lerp(-0.5f, 0, value), 0, 0);
        foreground.transform.localScale = newScale;
        foreground.transform.localPosition = newLocalPosition;
    }
}