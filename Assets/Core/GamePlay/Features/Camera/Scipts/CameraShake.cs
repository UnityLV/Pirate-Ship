using UnityEngine;
using System.Collections;
using Sirenix.OdinInspector;

public class CameraShake : MonoBehaviour
{
    private Coroutine shakeCoroutine;
    private Vector3 shakeOffset = Vector3.zero;

    [Button]
    public void Shake(float duration = 0.2f, float magnitude = 0.2f)
    {
        if (shakeCoroutine != null)
            StopCoroutine(shakeCoroutine);
        shakeCoroutine = StartCoroutine(ShakeCoroutine(duration, magnitude));
    }

    private IEnumerator ShakeCoroutine(float duration, float magnitude)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            shakeOffset = Random.insideUnitSphere * magnitude;
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }
        shakeOffset = Vector3.zero;
        shakeCoroutine = null;
    }

    // Получить текущий "шейковый" оффсет (можно добавить к финальной позиции камеры)
    public Vector3 GetShakeOffset()
    {
        return shakeOffset;
    }
}