using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class SliderFillText : MonoBehaviour
{
    public TMP_Text text;
    private Slider slider;

    private void Awake()
    {
        slider = GetComponent<Slider>();
        SetText(slider.normalizedValue);
        slider.onValueChanged.AddListener(_ => SetText(slider.normalizedValue));
    }

    private void SetText(float value)
    {
        text.text = $"{value*100f:N0}%";
    }
}