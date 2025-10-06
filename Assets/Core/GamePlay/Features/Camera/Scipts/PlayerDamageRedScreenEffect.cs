using System;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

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

        _seq = DOTween.Sequence();
        _seq.Append(redScreen.DOFade(effectAlpha, fadeInTime).SetEase(Ease.OutQuad));
        _seq.Append(redScreen.DOFade(0f, fadeOutTime).SetEase(Ease.InQuad));

        // Отключаем компонент, когда альфа опустится до 0
        _seq.OnUpdate(() =>
        {
            if (Mathf.Approximately(redScreen.color.a, 0f))
                redScreen.enabled = false;
        });
        _seq.OnComplete(() =>
        {
            redScreen.enabled = false;
            var col = redScreen.color;
            col.a = 0f;
            redScreen.color = col;
        });
    }
}