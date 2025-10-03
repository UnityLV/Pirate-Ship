using UnityEngine;

using UnityEngine;

public class Ticker : MonoBehaviour
{
    private void OnEnable()
    {
        InvokeRepeating(nameof(RaiseEverySecond), 1f, 1f);
    }

    private void OnDisable()
    {
        CancelInvoke(nameof(RaiseEverySecond));
    }

    private void RaiseEverySecond()
    {
        GameEventBus.OnEverySecond?.Invoke();
    }
}
