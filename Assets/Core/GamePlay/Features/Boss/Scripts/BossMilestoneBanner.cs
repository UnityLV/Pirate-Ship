using Ami.BroAudio;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Shows the blocking Loop 1 completion modal ("AWESOME ! You did it !" + Ok button, matching Frantic Frigates),
/// and non-blocking banners for fake-out endings and Loop 2+ clears.
/// </summary>
public class BossMilestoneBanner : MonoBehaviour
{
    public static bool IsModalOpen { get; private set; }

    [Header("References")]
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private RectTransform panelTransform;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text subtitleText;
    [SerializeField] private Button okButton;
    [SerializeField] private SoundID milestoneSound;

    [Header("Timing (unscaled)")]
    [SerializeField] private float fadeInDuration = 0.25f;
    [SerializeField] private float holdDuration = 2.4f;
    [SerializeField] private float fadeOutDuration = 0.35f;

    [Header("Templates")]
    [SerializeField] private string firstLoopTitle = "AWESOME ! You did it !";
    [SerializeField] private string firstLoopSubtitle = "You'll now face endless wave of enemies, try to get the best score and get all medals !";
    [SerializeField] private string loopTitleFormat = "LOOP {0} CLEARED!";
    [SerializeField] private string loopSubtitle = "Endless waves ahead — beat your best score!";
    [SerializeField] private string fakeOutTitle = "VICTORY... OR IS IT?";
    [SerializeField] private string fakeOutSubtitle = "Brace yourself!";

    private Sequence bannerSequence;
    private float modalOpenedAtUnscaled;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        IsModalOpen = false;
    }

    private void Awake()
    {
        IsModalOpen = false;
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
            canvasGroup.interactable = false;
        }
        EnsureOkButtonExists();
        if (okButton != null)
        {
            okButton.gameObject.SetActive(false);
            okButton.onClick.RemoveListener(DismissModal);
            okButton.onClick.AddListener(DismissModal);
        }
    }

    private void EnsureOkButtonExists()
    {
        if (okButton != null || panelTransform == null) return;

        var existing = panelTransform.Find("OkButton");
        if (existing != null)
        {
            okButton = existing.GetComponent<Button>();
            return;
        }

        var btnGo = new GameObject("OkButton", typeof(RectTransform), typeof(Image), typeof(Button));
        btnGo.transform.SetParent(panelTransform, false);
        var rt = btnGo.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0f);
        rt.anchorMax = new Vector2(0.5f, 0f);
        rt.pivot = new Vector2(0.5f, 0f);
        rt.anchoredPosition = new Vector2(0f, 18f);
        rt.sizeDelta = new Vector2(180f, 54f);

        var img = btnGo.GetComponent<Image>();
        img.color = new Color(0.11f, 0.51f, 0.78f, 1f);

        var labelGo = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
        labelGo.transform.SetParent(btnGo.transform, false);
        var labelRt = labelGo.GetComponent<RectTransform>();
        labelRt.anchorMin = Vector2.zero;
        labelRt.anchorMax = Vector2.one;
        labelRt.offsetMin = Vector2.zero;
        labelRt.offsetMax = Vector2.zero;

        var label = labelGo.GetComponent<TextMeshProUGUI>();
        label.text = "Ok";
        label.fontSize = 28;
        label.color = Color.white;
        label.alignment = TextAlignmentOptions.Center;
        if (titleText != null && titleText.font != null)
        {
            label.font = titleText.font;
        }

        okButton = btnGo.GetComponent<Button>();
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
        if (IsModalOpen)
        {
            IsModalOpen = false;
            Time.timeScale = 1f;
        }
    }

    private void Update()
    {
        if (!IsModalOpen) return;
        if (Time.unscaledTime - modalOpenedAtUnscaled < 0.2f) return;

        var kb = Keyboard.current;
        if (kb != null && (kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame || kb.escapeKey.wasPressedThisFrame))
        {
            DismissModal();
        }
    }

    private void OnLoopCompleted(int completedLoop)
    {
        if (completedLoop == 1)
        {
            ShowLoop1Modal();
        }
        else
        {
            ShowBanner(string.Format(loopTitleFormat, completedLoop), loopSubtitle);
        }
    }

    public void ShowLoop1Modal()
    {
        if (titleText != null) titleText.text = firstLoopTitle;
        if (subtitleText != null) subtitleText.text = firstLoopSubtitle;

        if (milestoneSound.IsValid())
        {
            BroAudio.Play(milestoneSound);
        }

        EnsureOkButtonExists();
        if (okButton != null)
        {
            okButton.onClick.RemoveListener(DismissModal);
            okButton.onClick.AddListener(DismissModal);
            okButton.gameObject.SetActive(true);
        }

        if (panelTransform != null && panelTransform.sizeDelta.y < 260f)
        {
            panelTransform.sizeDelta = new Vector2(Mathf.Max(panelTransform.sizeDelta.x, 760f), 300f);
        }

        Time.timeScale = 0f;
        IsModalOpen = true;
        modalOpenedAtUnscaled = Time.unscaledTime;

        bannerSequence?.Kill();
        bannerSequence = DOTween.Sequence().SetUpdate(true).SetLink(gameObject);

        if (panelTransform != null)
        {
            panelTransform.localScale = Vector3.one * 0.85f;
            bannerSequence.Join(panelTransform.DOScale(Vector3.one, fadeInDuration).SetEase(Ease.OutBack));
        }

        if (canvasGroup != null)
        {
            canvasGroup.blocksRaycasts = true;
            canvasGroup.interactable = true;
            canvasGroup.alpha = 0f;
            bannerSequence.Join(canvasGroup.DOFade(1f, fadeInDuration).SetEase(Ease.OutCubic));
        }
    }

    public void DismissModal()
    {
        if (!IsModalOpen) return;
        IsModalOpen = false;

        bannerSequence?.Kill();
        bannerSequence = null;

        if (okButton != null) okButton.gameObject.SetActive(false);
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
            canvasGroup.interactable = false;
        }

        Time.timeScale = 1f;
    }

    public void ShowFakeOutEnding()
    {
        ShowBanner(fakeOutTitle, fakeOutSubtitle);
    }

    public void ShowBanner(string title, string subtitle)
    {
        if (IsModalOpen) return;
        if (okButton != null) okButton.gameObject.SetActive(false);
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
            canvasGroup.blocksRaycasts = false;
            canvasGroup.interactable = false;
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
