using UnityEngine;
using UnityEngine.UI;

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
