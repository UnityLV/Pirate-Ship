using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// disables gameplay components right away so dying object plays fx without fighting or taking hits
/// </summary>
public class AnimateAndDestroyOnDead : MonoBehaviour, IDeadCallbackReceiver
{
    public float delayBeforeDestroy;
    public UnityEvent play;
    public GameObject toInstantiate;

    public void OnDead()
    {
        foreach (var c in GetComponentsInChildren<Shooting>()) c.enabled = false;
        foreach (var c in GetComponentsInChildren<EnemyMovement>()) c.enabled = false;
        foreach (var c in GetComponentsInChildren<Health>()) c.enabled = false;
        foreach (var c in GetComponentsInChildren<Collider2D>()) c.enabled = false;
        foreach (var c in GetComponentsInChildren<Rigidbody2D>()) c.Sleep();
        play.Invoke();
        Destroy(gameObject, delayBeforeDestroy);
        if (toInstantiate != null)
        {
            Instantiate(toInstantiate, transform.position, Quaternion.identity);
        }
    }
}


/// <summary>
/// flashes sprite on hit and restores original color (also on disable for pooled reuse)
/// </summary>
public class AnimateTakeDamage : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;
    [SerializeField] private Color flashColor = new Color(1f, 0.4f, 0.4f, 1f);
    [SerializeField] private float flashDuration = 0.14f;

    private Color originalColor;
    private bool colorCaptured;
    private Tween flashTween;

    private void Awake()
    {
        CaptureOriginalColor();
    }

    private void CaptureOriginalColor()
    {
        if (colorCaptured || spriteRenderer == null) return;
        originalColor = spriteRenderer.color;
        colorCaptured = true;
    }

    public void Animate()
    {
        if (spriteRenderer == null) return;
        CaptureOriginalColor();

        flashTween?.Kill();
        spriteRenderer.color = flashColor;
        flashTween = DOTween.To(
                () => spriteRenderer != null ? spriteRenderer.color : originalColor,
                c => { if (spriteRenderer != null) spriteRenderer.color = c; },
                originalColor,
                flashDuration)
            .SetEase(Ease.OutCubic)
            .SetLink(gameObject);
    }

    private void OnDisable()
    {
        flashTween?.Kill();
        flashTween = null;
        if (colorCaptured && spriteRenderer != null)
        {
            spriteRenderer.color = originalColor;
        }
    }
}