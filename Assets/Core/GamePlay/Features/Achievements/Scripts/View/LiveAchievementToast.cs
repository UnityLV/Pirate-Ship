using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;

/// <summary>
/// Non-blocking bottom-left toast shown during gameplay when a medal/achievement unlocks
/// (matching Frantic Frigates' "Bonus: $X" live notification).
/// </summary>
public class LiveAchievementToast : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private RectTransform panelTransform;
    [SerializeField] private TMP_Text bonusText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private float fadeInDuration = 0.2f;
    [SerializeField] private float holdDuration = 3.0f;
    [SerializeField] private float fadeOutDuration = 0.35f;

    private readonly Queue<AchievementDefinition> queue = new();
    private Sequence activeSequence;
    private bool isShowing;

    private void Awake()
    {
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
            canvasGroup.interactable = false;
        }
    }

    private void OnEnable()
    {
        Event.AchievementUnlocked += OnAchievementUnlocked;
    }

    private void OnDisable()
    {
        Event.AchievementUnlocked -= OnAchievementUnlocked;
        activeSequence?.Kill();
        activeSequence = null;
        isShowing = false;
        queue.Clear();
        if (canvasGroup != null) canvasGroup.alpha = 0f;
    }

    private void OnAchievementUnlocked(AchievementDefinition definition)
    {
        if (definition == null) return;
        queue.Enqueue(definition);
        if (!isShowing)
        {
            ShowNext();
        }
    }

    private void ShowNext()
    {
        if (queue.Count == 0)
        {
            isShowing = false;
            return;
        }

        isShowing = true;
        var def = queue.Dequeue();

        if (bonusText != null) bonusText.text = $"Bonus: ${def.rewardStartCoins}";
        if (descriptionText != null) descriptionText.text = def.Description;

        activeSequence?.Kill();
        activeSequence = DOTween.Sequence().SetUpdate(true).SetLink(gameObject);

        if (panelTransform != null)
        {
            panelTransform.localScale = Vector3.one * 0.92f;
            activeSequence.Join(panelTransform.DOScale(Vector3.one, fadeInDuration).SetEase(Ease.OutBack));
        }

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            activeSequence.Join(canvasGroup.DOFade(1f, fadeInDuration).SetEase(Ease.OutCubic));
            activeSequence.AppendInterval(holdDuration);
            activeSequence.Append(canvasGroup.DOFade(0f, fadeOutDuration).SetEase(Ease.InCubic));
        }
        else
        {
            activeSequence.AppendInterval(holdDuration);
        }

        activeSequence.OnComplete(ShowNext);
    }
}
