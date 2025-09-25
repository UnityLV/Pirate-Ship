using System;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ButtonPressFlag : MonoBehaviour
{
    public bool IsPressed { get; private set; } = false;

    private void Awake()
    {
        var button = GetComponent<Button>();
        button.onClick.AddListener(() => IsPressed = true);
    }

    private void LateUpdate()
    {
        IsPressed = false;
    }
}
