using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[RequireComponent(typeof(Toggle))]
public class ToggleSignal : MonoBehaviour
{
    public UnityEvent activated;
    private void OnEnable()
    {
        GetComponent<Toggle>().onValueChanged.AddListener(OnChanged);
    }

    private void OnChanged(bool arg0)
    {
        if (arg0)
        {
            activated?.Invoke();
        }
    }
}