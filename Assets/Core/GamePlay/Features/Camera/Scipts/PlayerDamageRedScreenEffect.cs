using System;
using DG.Tweening;
using NaughtyAttributes;
using UnityEngine;

/// <summary>
/// triggers camera shake and a brief unscaled red vignette flash when player takes damage
/// </summary>
public class PlayerDamageRedScreenEffect : MonoBehaviour
{
    [SerializeField] private float fadeInTime = 0.1f;
    [SerializeField] private float fadeOutTime = 0.1f;
    [SerializeField] private float effectAlpha = 0.6f;

    private Sequence _seq;

    private void Awake()
    {
        if (redScreen != null)
        {
            var c = redScreen.color;
            c.a = 0f;
            redScreen.color = c;
            redScreen.enabled = false;
        }
    }

    private void OnEnable()
    {
        playerHelath.HealthChanged += OnPlayerHealthChanged;
    }

    private void OnDisable()
    {
        playerHelath.HealthChanged -= OnPlayerHealthChanged;
        _seq?.Kill();
    }

    private void OnPlayerHealthChanged(int delta)
    {
        try
        {
            if (delta >= 0 || redScreen == null)
                return;

            cameraShake.Shake(0.2f,0.3f);
            PlayRedScreenTween();
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
    }

    [Button]
    private void PlayRedScreenTween()
    {
        redScreen.enabled = true;
        if (_seq != null && _seq.IsActive())
            _seq.Kill();

        // Сразу сбрасываем альфу в 0
        var c = redScreen.color;
        c.a = 0f;
        redScreen.color = c;

        _seq = DOTween.Sequence().SetUpdate(true);
        _seq.Append(redScreen.DOFade(effectAlpha, fadeInTime).SetEase(Ease.OutQuad));
        _seq.Append(redScreen.DOFade(0f, fadeOutTime).SetEase(Ease.InQuad));
        _seq.OnComplete(() =>
        {
            if (redScreen == null) return;
            redScreen.enabled = false;
            var col = redScreen.color;
            col.a = 0f;
            redScreen.color = col;
        });
    }
}