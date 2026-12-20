using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[RequireComponent(typeof(Toggle))]
public class ToggleSignal : MonoBehaviour
{
    public UnityEvent activated;
    private Toggle toggle;

    private void Awake()
    {
        toggle = GetComponent<Toggle>();
    }

    private void OnEnable()
    {
        toggle.onValueChanged.AddListener(OnChanged);
    }

    private void OnDisable()
    {
        toggle.onValueChanged.RemoveListener(OnChanged);
    }

    private void OnChanged(bool arg0)
    {
        if (arg0)
        {
            activated?.Invoke();
        }
    }
}