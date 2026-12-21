using UnityEngine;
using System.Collections;
using NaughtyAttributes;

/// <summary>
/// produces a random unscaled-time shake offset for the camera to add after movement
/// </summary>
public class CameraShake : MonoBehaviour
{
    private Coroutine shakeCoroutine;
    private Vector2 shakeOffset = Vector3.zero;

    [Button]
    public void Shake(float duration = 0.1f, float magnitude = 0.1f)
    {
        if (shakeCoroutine != null)
            StopCoroutine(shakeCoroutine);
        shakeCoroutine = StartCoroutine(ShakeCoroutine(duration, magnitude));
    }

    private void OnDisable()
    {
        if (shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
            shakeCoroutine = null;
        }
        shakeOffset = Vector2.zero;
    }

    private IEnumerator ShakeCoroutine(float duration, float magnitude)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            shakeOffset = Random.insideUnitCircle * magnitude;
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }
        shakeOffset = Vector2.zero;
        shakeCoroutine = null;
    }

    // Получить текущий "шейковый" оффсет (можно добавить к финальной позиции камеры)
    public Vector3 GetShakeOffset()
    {
        return shakeOffset;
    }
}