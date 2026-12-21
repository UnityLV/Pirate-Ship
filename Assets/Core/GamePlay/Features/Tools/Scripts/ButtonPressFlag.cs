using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// turns a UI button click into a one-frame IsPressed flag polled during Update
/// </summary>
[RequireComponent(typeof(Button))]
public class ButtonPressFlag : MonoBehaviour
{
    private bool pendingPress;
    public bool IsPressed { get; private set; }

    private void Awake()
    {
        var button = GetComponent<Button>();
        button.onClick.AddListener(() => pendingPress = true);
    }

    private void Update()
    {
        IsPressed = pendingPress;
        pendingPress = false;
    }
}
