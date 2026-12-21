using Ami.BroAudio;
using DG.Tweening;
using TMPro;
using UnityEngine;

/// <summary>
/// Non-blocking milestone banner for boss phase fake-out endings ("Victory... or is it?")
/// and loop completion moments. Safe to attach to a CanvasGroup banner object in GamePlay.
/// </summary>
public class BossMilestoneBanner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private RectTransform panelTransform;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text subtitleText;
    [SerializeField] private SoundID milestoneSound;

    [Header("Timing (unscaled)")]
    [SerializeField] private float fadeInDuration = 0.25f;
    [SerializeField] private float holdDuration = 2.4f;
    [SerializeField] private float fadeOutDuration = 0.35f;

    [Header("Templates")]
    [SerializeField] private string loopTitleFormat = "LOOP {0} CLEARED!";
    [SerializeField] private string loopSubtitle = "Endless waves ahead — beat your best score!";
    [SerializeField] private string fakeOutTitle = "VICTORY... OR IS IT?";
    [SerializeField] private string fakeOutSubtitle = "Brace yourself!";

    private Sequence bannerSequence;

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
        Event.LoopCompleted += OnLoopCompleted;
        Event.BossFakeOutEnding += ShowFakeOutEnding;
    }

    private void OnDisable()
    {
        Event.LoopCompleted -= OnLoopCompleted;
        Event.BossFakeOutEnding -= ShowFakeOutEnding;
        bannerSequence?.Kill();
        bannerSequence = null;
    }

    private void OnLoopCompleted(int completedLoop)
    {
        ShowBanner(string.Format(loopTitleFormat, completedLoop), loopSubtitle);
    }

    public void ShowFakeOutEnding()
    {
        ShowBanner(fakeOutTitle, fakeOutSubtitle);
    }

    public void ShowBanner(string title, string subtitle)
    {
        if (titleText != null) titleText.text = title;
        if (subtitleText != null) subtitleText.text = subtitle;

        if (milestoneSound.IsValid())
        {
            BroAudio.Play(milestoneSound);
        }

        bannerSequence?.Kill();
        bannerSequence = DOTween.Sequence().SetUpdate(true).SetLink(gameObject);

        if (panelTransform != null)
        {
            panelTransform.localScale = Vector3.one * 0.85f;
            bannerSequence.Join(panelTransform.DOScale(Vector3.one, fadeInDuration).SetEase(Ease.OutBack));
        }

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            bannerSequence.Join(canvasGroup.DOFade(1f, fadeInDuration).SetEase(Ease.OutCubic));
            bannerSequence.AppendInterval(holdDuration);
            bannerSequence.Append(canvasGroup.DOFade(0f, fadeOutDuration).SetEase(Ease.InCubic));
        }
        else
        {
            bannerSequence.AppendInterval(holdDuration);
        }
    }
}
