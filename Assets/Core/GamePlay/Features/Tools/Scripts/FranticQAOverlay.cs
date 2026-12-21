#if UNITY_EDITOR
using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Editor-only floating in-game QA window built with real uGUI Canvas + GraphicRaycaster
/// so buttons and dragging work identically in Game View and Device Simulator.
/// Completely stripped from player builds.
/// </summary>
public class FranticQAOverlay : MonoBehaviour
{
    public static bool ShowOverlay = true;
    public static bool WindowExpanded = false;

    // Actions wired automatically by Editor assembly (FranticQACore)
    public static Func<string> GetStatusSummary;
    public static Func<bool> IsGodMode;
    public static Action<bool> SetGodMode;
    public static Action<float> SetTimeScale;
    public static Action SkipGuide;
    public static Action ToggleShop;
    public static Action PresetFresh;
    public static Action PresetMid;
    public static Action PresetLate;
    public static Action PresetNgPlus;
    public static Action FullHeal;
    public static Action Damage1;
    public static Action KillPlayer;
    public static Action<int> AddCoins;
    public static Action<int> SetShipLevel;
    public static Action MaxBuild;
    public static Action UnlockStock;
    public static Action TriggerNextBoss;
    public static Action<int, bool> SpawnBoss;
    public static Action<float> SetBossPhase;
    public static Action KillBoss;
    public static Action<int> SetLoop;
    public static Action SpawnSharks;
    public static Action SpawnShips;
    public static Action SpawnMiniBoss;
    public static Action SpawnChest;
    public static Action ClearAll;
    public static Action TestNewStock;
    public static Action TestFakeOut;
    public static Action TestLoopBanner;
    public static Action TestMedalToast;
    public static Func<string> RunSmokeTests;

    private static FranticQAOverlay instance;

    private Canvas canvas;
    private GameObject toggleButtonGo;
    private TMP_Text toggleLabel;
    private Image toggleBg;
    private GameObject windowPanel;
    private TMP_Text statusText;
    private TMP_Text godLabel;
    private Image godBg;
    private TMP_Text smokeText;
    private GameObject smokeBox;
    private TMP_FontAsset font;
    private float nextStatusRefresh;
    private bool lastShowOverlay;
    private bool lastExpanded;

    private static readonly Color PanelColor = new Color(0.09f, 0.12f, 0.17f, 0.96f);
    private static readonly Color HeaderColor = new Color(0.14f, 0.21f, 0.30f, 1f);
    private static readonly Color BtnColor = new Color(0.22f, 0.29f, 0.39f, 1f);
    private static readonly Color AccentColor = new Color(0.18f, 0.56f, 0.86f, 1f);
    private static readonly Color GodColor = new Color(0.88f, 0.52f, 0.14f, 1f);
    private static readonly Color CloseColor = new Color(0.72f, 0.22f, 0.24f, 1f);
    private static readonly Color SectionTextColor = new Color(0.72f, 0.86f, 1f, 1f);

    // Always start collapsed on Play Mode entry (even with Domain Reload disabled)
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        WindowExpanded = false;
        instance = null;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        if (instance != null) return;
        WindowExpanded = false;
        var go = new GameObject("[EditorOnly] FranticQAOverlay", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        DontDestroyOnLoad(go);
        instance = go.AddComponent<FranticQAOverlay>();
        instance.EnsureInitialized();
    }

    private bool initialized;

    private void Awake()
    {
        EnsureInitialized();
    }

    private void EnsureInitialized()
    {
        if (initialized) return;
        initialized = true;
        font = ResolveFont();
        BuildUi();
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        ApplyVisibility();
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        if (instance == this) instance = null;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ApplyVisibility();
    }

    private void Update()
    {
        if (lastShowOverlay != ShowOverlay || lastExpanded != WindowExpanded)
        {
            ApplyVisibility();
        }

        if (!ShowOverlay || !WindowExpanded) return;

        if (Time.unscaledTime >= nextStatusRefresh)
        {
            nextStatusRefresh = Time.unscaledTime + 0.15f;
            RefreshStatus();
        }
    }

    public static void SetExpanded(bool expanded)
    {
        WindowExpanded = expanded;
        if (instance != null)
        {
            instance.ApplyVisibility();
        }
    }

    private void ApplyVisibility()
    {
        lastShowOverlay = ShowOverlay;
        lastExpanded = WindowExpanded;

        string sceneName = SceneManager.GetActiveScene().name;
        bool allowedScene = sceneName != "Init" && sceneName != "Transition";
        bool show = ShowOverlay && allowedScene;

        if (canvas != null) canvas.enabled = show;
        if (toggleButtonGo != null) toggleButtonGo.SetActive(show);
        if (toggleLabel != null) toggleLabel.text = WindowExpanded ? "QA ×" : "QA";
        if (toggleBg != null)
        {
            bool god = IsGodMode != null && IsGodMode();
            toggleBg.color = WindowExpanded ? AccentColor : (god ? GodColor : new Color(0.16f, 0.22f, 0.30f, 0.94f));
        }

        if (windowPanel != null)
        {
            windowPanel.SetActive(show && WindowExpanded);
        }

        if (show && WindowExpanded)
        {
            RefreshStatus();
        }
    }

    private void RefreshStatus()
    {
        if (statusText != null && GetStatusSummary != null)
        {
            statusText.text = GetStatusSummary();
        }

        bool god = IsGodMode != null && IsGodMode();
        if (godLabel != null) godLabel.text = god ? "God ON" : "God";
        if (godBg != null) godBg.color = god ? GodColor : BtnColor;
        if (toggleBg != null && !WindowExpanded)
        {
            toggleBg.color = god ? GodColor : new Color(0.16f, 0.22f, 0.30f, 0.94f);
        }
    }

    private void BuildUi()
    {
        canvas = GetComponent<Canvas>();
        if (canvas == null) canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 32000;

        var scaler = GetComponent<CanvasScaler>();
        if (scaler == null) scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1440f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        if (GetComponent<GraphicRaycaster>() == null) gameObject.AddComponent<GraphicRaycaster>();

        // Floating toggle button bottom-right (safe from HUD & Joystick)
        toggleButtonGo = CreatePanel("QA_ToggleButton", transform, new Color(0.16f, 0.22f, 0.30f, 0.94f));
        toggleBg = toggleButtonGo.GetComponent<Image>();
        var tRt = toggleButtonGo.GetComponent<RectTransform>();
        tRt.anchorMin = new Vector2(1f, 0f);
        tRt.anchorMax = new Vector2(1f, 0f);
        tRt.pivot = new Vector2(1f, 0f);
        tRt.sizeDelta = new Vector2(104f, 52f);
        tRt.anchoredPosition = new Vector2(-18f, 18f);

        var tBtn = toggleButtonGo.AddComponent<Button>();
        tBtn.targetGraphic = toggleBg;
        tBtn.onClick.AddListener(() => SetExpanded(!WindowExpanded));

        toggleLabel = CreateText("Label", toggleButtonGo.transform, "QA", 22, FontStyles.Bold, TextAlignmentOptions.Center, Color.white);
        StretchFull(toggleLabel.rectTransform);

        // Main draggable window panel (auto-sized vertically so nothing ever clips)
        windowPanel = CreatePanel("QA_Window", transform, PanelColor);
        var wRt = windowPanel.GetComponent<RectTransform>();
        wRt.anchorMin = new Vector2(0.5f, 0.5f);
        wRt.anchorMax = new Vector2(0.5f, 0.5f);
        wRt.pivot = new Vector2(0.5f, 0.5f);
        wRt.sizeDelta = new Vector2(600f, 0f);
        wRt.anchoredPosition = new Vector2(0f, 0f);

        var windowLayout = windowPanel.AddComponent<VerticalLayoutGroup>();
        windowLayout.padding = new RectOffset(12, 12, 10, 12);
        windowLayout.spacing = 5f;
        windowLayout.childControlWidth = true;
        windowLayout.childControlHeight = true;
        windowLayout.childForceExpandWidth = true;
        windowLayout.childForceExpandHeight = false;

        var fitter = windowPanel.AddComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        // Draggable header bar with dedicated compact Close button
        var header = CreatePanel("Header", windowPanel.transform, HeaderColor);
        AddLayoutElement(header, 42f);
        var drag = header.AddComponent<QADragHandle>();
        drag.Target = wRt;

        var headerLayout = header.AddComponent<HorizontalLayoutGroup>();
        headerLayout.padding = new RectOffset(12, 6, 4, 4);
        headerLayout.spacing = 8f;
        headerLayout.childAlignment = TextAnchor.MiddleLeft;
        headerLayout.childControlWidth = true;
        headerLayout.childControlHeight = true;
        headerLayout.childForceExpandWidth = false;
        headerLayout.childForceExpandHeight = true;

        var title = CreateText("Title", header.transform, "Frantic QA (тащи за шапку)", 20, FontStyles.Bold, TextAlignmentOptions.Left, Color.white);
        var titleLe = title.gameObject.AddComponent<LayoutElement>();
        titleLe.flexibleWidth = 1f;

        var closeBtnGo = CreateButton("CloseButton", header.transform, "×", CloseColor, () => SetExpanded(false), 24);
        var closeLe = closeBtnGo.AddComponent<LayoutElement>();
        closeLe.preferredWidth = 42f;
        closeLe.minWidth = 42f;
        closeLe.flexibleWidth = 0f;

        // Status box
        var statusBox = CreatePanel("StatusBox", windowPanel.transform, new Color(0.15f, 0.21f, 0.29f, 1f));
        AddLayoutElement(statusBox, 36f);
        statusText = CreateText("StatusText", statusBox.transform, "HP - | $ - | Lv.-", 17, FontStyles.Bold, TextAlignmentOptions.Center, new Color(0.95f, 0.98f, 1f));
        StretchFull(statusText.rectTransform, 4f);

        // Speed
        AddSectionLabel("Скорость");
        AddButtonRow(
            ("0x", () => SetTimeScale?.Invoke(0f)),
            ("0.5x", () => SetTimeScale?.Invoke(0.5f)),
            ("1x", () => SetTimeScale?.Invoke(1f)),
            ("2x", () => SetTimeScale?.Invoke(2f)),
            ("4x", () => SetTimeScale?.Invoke(4f))
        );

        // Presets
        AddSectionLabel("Пресеты забега");
        AddButtonRow(
            ("Старт", () => PresetFresh?.Invoke()),
            ("Серед.", () => PresetMid?.Invoke()),
            ("Финал", () => PresetLate?.Invoke()),
            ("NG+2", () => PresetNgPlus?.Invoke())
        );

        // Player & Shop
        AddSectionLabel("Игрок и магазин");
        var pRow1 = CreateRow("PlayerRow1", 38f);
        var godGo = CreateButton("GodBtn", pRow1.transform, "God", BtnColor, () =>
        {
            bool next = !(IsGodMode != null && IsGodMode());
            SetGodMode?.Invoke(next);
            RefreshStatus();
        });
        godBg = godGo.GetComponent<Image>();
        godLabel = godGo.GetComponentInChildren<TMP_Text>();
        CreateButton("HealBtn", pRow1.transform, "Хил", BtnColor, () => FullHeal?.Invoke());
        CreateButton("DmgBtn", pRow1.transform, "-1 HP", BtnColor, () => Damage1?.Invoke());
        CreateButton("KillBtn", pRow1.transform, "Убить", BtnColor, () => KillPlayer?.Invoke());

        AddButtonRow(
            ("+$500", () => AddCoins?.Invoke(500)),
            ("Фулл", () => MaxBuild?.Invoke()),
            ("Сток", () => UnlockStock?.Invoke()),
            ("Магаз", () => ToggleShop?.Invoke())
        );

        var shipRow = CreateRow("ShipRow", 38f);
        var shipLbl = CreateText("ShipLbl", shipRow.transform, "Корабль:", 17, FontStyles.Bold, TextAlignmentOptions.Left, SectionTextColor);
        var shipLe = shipLbl.gameObject.AddComponent<LayoutElement>();
        shipLe.preferredWidth = 96f;
        shipLe.flexibleWidth = 0f;
        for (int lv = 1; lv <= 5; lv++)
        {
            int captured = lv;
            CreateButton($"Lv{lv}", shipRow.transform, lv.ToString(), BtnColor, () => SetShipLevel?.Invoke(captured));
        }

        // Bosses
        AddSectionLabel("Боссы и круг");
        AddButtonRow(
            ("След.", () => TriggerNextBoss?.Invoke()),
            ("B1", () => SpawnBoss?.Invoke(0, false)),
            ("B2", () => SpawnBoss?.Invoke(1, false)),
            ("B3", () => SpawnBoss?.Invoke(2, false)),
            ("3.1", () => SpawnBoss?.Invoke(2, true))
        );
        AddButtonRow(
            ("Фаза 2", () => SetBossPhase?.Invoke(0.65f)),
            ("Фаза 3", () => SetBossPhase?.Invoke(0.32f)),
            ("Убить", () => KillBoss?.Invoke()),
            ("L1", () => SetLoop?.Invoke(1)),
            ("L2", () => SetLoop?.Invoke(2))
        );

        // Enemies & Pickups
        AddSectionLabel("Враги и лут");
        AddButtonRow(
            ("5 Акул", () => SpawnSharks?.Invoke()),
            ("3 Кор.", () => SpawnShips?.Invoke()),
            ("МиниB1", () => SpawnMiniBoss?.Invoke()),
            ("Сундук", () => SpawnChest?.Invoke()),
            ("Очист.", () => ClearAll?.Invoke())
        );

        // Notifications
        AddSectionLabel("Проверка плашек");
        AddButtonRow(
            ("Гайд×", () => SkipGuide?.Invoke()),
            ("Сток!", () => TestNewStock?.Invoke()),
            ("Фейк", () => TestFakeOut?.Invoke()),
            ("Круг", () => TestLoopBanner?.Invoke()),
            ("Мед.", () => TestMedalToast?.Invoke())
        );

        // Smoke tests
        var smokeBtn = CreateButton("SmokeTestsBtn", windowPanel.transform, "Запустить Smoke-тесты", AccentColor, () =>
        {
            if (RunSmokeTests == null) return;
            smokeText.text = RunSmokeTests();
            smokeBox.SetActive(true);
        }, 18);
        AddLayoutElement(smokeBtn, 46f);

        smokeBox = CreatePanel("SmokeResultBox", windowPanel.transform, new Color(0.12f, 0.25f, 0.18f, 1f));
        AddLayoutElement(smokeBox, 40f);
        smokeText = CreateText("SmokeResultText", smokeBox.transform, "", 17, FontStyles.Bold, TextAlignmentOptions.Center, Color.white);
        StretchFull(smokeText.rectTransform, 4f);
        smokeBox.SetActive(false);
    }

    private void AddSectionLabel(string text)
    {
        var lbl = CreateText($"Sec_{text}", windowPanel.transform, text, 16, FontStyles.Bold, TextAlignmentOptions.Left, SectionTextColor);
        AddLayoutElement(lbl.gameObject, 18f);
    }

    private GameObject CreateRow(string name, float height)
    {
        var row = new GameObject(name, typeof(RectTransform));
        row.transform.SetParent(windowPanel.transform, false);
        var layout = row.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = 6f;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = true;
        AddLayoutElement(row, height);
        return row;
    }

    private void AddButtonRow(params (string label, Action action)[] items)
    {
        var row = CreateRow("Row", 38f);
        foreach (var (label, action) in items)
        {
            var captured = action;
            CreateButton(label, row.transform, label, BtnColor, () => captured?.Invoke());
        }
    }

    private GameObject CreatePanel(string name, Transform parent, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var img = go.GetComponent<Image>();
        img.color = color;
        return go;
    }

    private GameObject CreateButton(string name, Transform parent, string label, Color bgColor, Action onClick, float fontSize = 18)
    {
        var go = CreatePanel(name, parent, bgColor);
        var img = go.GetComponent<Image>();
        var btn = go.AddComponent<Button>();
        btn.targetGraphic = img;
        var colors = btn.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1.15f, 1.15f, 1.15f, 1f);
        colors.pressedColor = new Color(0.8f, 0.8f, 0.8f, 1f);
        btn.colors = colors;
        btn.onClick.AddListener(() => onClick?.Invoke());

        var txt = CreateText("Text", go.transform, label, fontSize, FontStyles.Bold, TextAlignmentOptions.Center, Color.white);
        StretchFull(txt.rectTransform, 2f);
        return go;
    }

    private TextMeshProUGUI CreateText(string name, Transform parent, string text, float fontSize, FontStyles style, TextAlignmentOptions alignment, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        var tmp = go.GetComponent<TextMeshProUGUI>();
        if (font != null) tmp.font = font;
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.fontStyle = style;
        tmp.alignment = alignment;
        tmp.color = color;
        tmp.raycastTarget = false;
        tmp.textWrappingMode = TextWrappingModes.NoWrap;
        return tmp;
    }

    private static void AddLayoutElement(GameObject go, float height)
    {
        var le = go.AddComponent<LayoutElement>();
        le.preferredHeight = height;
        le.minHeight = height;
        le.flexibleHeight = 0f;
    }

    private static void StretchFull(RectTransform rt, float padding = 0f)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(padding, padding);
        rt.offsetMax = new Vector2(-padding, -padding);
    }

    private static TMP_FontAsset ResolveFont()
    {
        if (TMP_Settings.defaultFontAsset != null) return TMP_Settings.defaultFontAsset;
        var loaded = Resources.FindObjectsOfTypeAll<TMP_FontAsset>();
        return loaded != null && loaded.Length > 0 ? loaded[0] : null;
    }

    private sealed class QADragHandle : MonoBehaviour, IDragHandler
    {
        public RectTransform Target;

        public void OnDrag(PointerEventData eventData)
        {
            if (Target == null) return;
            var canvas = Target.GetComponentInParent<Canvas>();
            float scale = canvas != null ? canvas.scaleFactor : 1f;
            if (scale <= 0f) scale = 1f;
            var pos = Target.anchoredPosition + eventData.delta / scale;
            if (canvas != null && canvas.transform is RectTransform canvasRt)
            {
                Vector2 halfCanvas = canvasRt.rect.size * 0.5f;
                Vector2 halfTarget = Target.rect.size * 0.5f;
                float maxX = Mathf.Max(0f, halfCanvas.x - halfTarget.x);
                float maxY = Mathf.Max(0f, halfCanvas.y - halfTarget.y);
                pos.x = Mathf.Clamp(pos.x, -maxX, maxX);
                pos.y = Mathf.Clamp(pos.y, -maxY, maxY);
            }
            Target.anchoredPosition = pos;
        }
    }
}
#endif
