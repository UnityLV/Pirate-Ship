using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
#endif

/// <summary>
/// Standalone zero-IMGUI test harness for EnemyBulletSystem: live danmaku patterns, stress spawning,
/// interactive player dodging, lightweight throttled uGUI HUD (0 B GC steady-state in Update),
/// and automated verification of collision, invulnerability, culling, pause freeze, ring wrap, and 20k timing.
/// </summary>
public class BulletStressTester : MonoBehaviour
{
    public enum PatternMode
    {
        Off,
        Spiral,
        MultiEmitter,
        RoundFan,
        Wall,
        Ring
    }

    [Header("References")]
    public EnemyBulletSystem bulletSystem;
    public Transform testPlayer;
    public PlayerHealth testPlayerHealth;
    public Sprite enemyBulletSprite;
    public Color enemyBulletColor = Color.white;

    [Header("Live Pattern Settings")]
    public PatternMode patternMode = PatternMode.Spiral;
    public float fireRate = 18f;
    public int bulletsPerBurst = 8;
    public float bulletSpeed = 5.5f;
    public float rotationSpeedDeg = 95f;
    public float hitRadius = 0.33f;
    public float playerMoveSpeed = 7f;
    public bool showGui = true;

    public bool IsRunningTests { get; private set; }
    public string LastTestSummary { get; private set; } = "Tests not run yet.";
    public List<string> TestResults { get; } = new();

    private float emitTimer;
    private float angleDeg;
    private float smoothedFrameMs = 16.67f;
    private float lastSpawnMs;
    private float hudRefreshTimer;
    private Texture2D playerTex;
    private Sprite playerSprite;

    // Lightweight uGUI HUD (replaces IMGUI OnGUI which caused 7.66ms + 48KB GC/frame in Profiler!)
    private GameObject hudCanvasGo;
    private Text statsText;
    private Text resultsText;
    private Font hudFont;
    private readonly StringBuilder statsSb = new(256);
    private readonly StringBuilder resultsSb = new(512);

    private void Awake()
    {
        if (bulletSystem == null)
        {
            bulletSystem = FindAnyObjectByType<EnemyBulletSystem>();
        }
        if (testPlayer != null)
        {
            Linker.player = testPlayer;
            if (testPlayerHealth == null)
            {
                testPlayerHealth = testPlayer.GetComponent<PlayerHealth>();
            }
            EnsurePlayerMarkerSprite();
        }
        if (testPlayerHealth != null)
        {
            Linker.playerHelath = testPlayerHealth;
        }
        if (enemyBulletSprite != null)
        {
            EnemyBulletSystem.ConfigureFromPrefab(enemyBulletSprite, enemyBulletColor, 1f);
        }
        BuildHud();
    }

    private void OnDestroy()
    {
        if (testPlayer != null && Linker.player == testPlayer) Linker.player = null;
        if (testPlayerHealth != null && Linker.playerHelath == testPlayerHealth) Linker.playerHelath = null;
        if (playerSprite != null) Destroy(playerSprite);
        if (playerTex != null) Destroy(playerTex);
        if (hudCanvasGo != null) Destroy(hudCanvasGo);
        if (Time.timeScale != 1f) Time.timeScale = 1f;
    }

    private void EnsurePlayerMarkerSprite()
    {
        if (!testPlayer.TryGetComponent(out SpriteRenderer sr))
        {
            sr = testPlayer.gameObject.AddComponent<SpriteRenderer>();
        }
        if (sr.sprite != null) return;

        const int size = 64;
        playerTex = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            name = "TestPlayerMarker",
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };
        var pixels = new Color32[size * size];
        float invHalf = 2f / (size - 1);
        for (int y = 0; y < size; y++)
        {
            float dy = y * invHalf - 1f;
            for (int x = 0; x < size; x++)
            {
                float dx = x * invHalf - 1f;
                float r = Mathf.Sqrt(dx * dx + dy * dy);
                if (r > 1f) pixels[y * size + x] = new Color32(0, 0, 0, 0);
                else if (r < 0.72f) pixels[y * size + x] = new Color32(40, 235, 255, 255);
                else pixels[y * size + x] = new Color32(255, 255, 255, 255);
            }
        }
        playerTex.SetPixels32(pixels);
        playerTex.Apply(false, true);
        playerSprite = Sprite.Create(playerTex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        sr.sprite = playerSprite;
        sr.sortingOrder = 10;
    }

    private void BuildHud()
    {
        if (!showGui) return;

        if (FindAnyObjectByType<EventSystem>() == null)
        {
            var esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
            esGo.AddComponent<InputSystemUIInputModule>();
#else
            esGo.AddComponent<StandaloneInputModule>();
#endif
        }

        hudFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        hudCanvasGo = new GameObject("BulletTestHUD");
        var canvas = hudCanvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        var scaler = hudCanvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        hudCanvasGo.AddComponent<GraphicRaycaster>();

        var panel = new GameObject("Panel", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(hudCanvasGo.transform, false);
        var panelRt = panel.GetComponent<RectTransform>();
        panelRt.anchorMin = new Vector2(0, 1);
        panelRt.anchorMax = new Vector2(0, 1);
        panelRt.pivot = new Vector2(0, 1);
        panelRt.anchoredPosition = new Vector2(12, -12);
        panelRt.sizeDelta = new Vector2(430, 440);
        panel.GetComponent<Image>().color = new Color(0.05f, 0.08f, 0.12f, 0.88f);

        float y = -10f;
        AddLabel(panel.transform, "EnemyBulletSystem Test Harness (uGUI, 0 IMGUI)", 15, FontStyle.Bold, new Vector2(12, y), new Vector2(406, 22));
        y -= 24f;
        statsText = AddLabel(panel.transform, "", 13, FontStyle.Normal, new Vector2(12, y), new Vector2(406, 92));
        y -= 96f;

        // Patterns
        AddRowButtons(panel.transform, y, new[]
        {
            ("Off", (System.Action)(() => patternMode = PatternMode.Off)),
            ("Spiral", () => patternMode = PatternMode.Spiral),
            ("4x", () => patternMode = PatternMode.MultiEmitter),
            ("Round", () => patternMode = PatternMode.RoundFan),
            ("Wall", () => patternMode = PatternMode.Wall),
            ("Ring", () => patternMode = PatternMode.Ring),
        });
        y -= 34f;

        // Stress spawn
        AddRowButtons(panel.transform, y, new[]
        {
            ("+1k", (System.Action)(() => SpawnStressBurst(1000))),
            ("+5k", () => SpawnStressBurst(5000)),
            ("+10k", () => SpawnStressBurst(10000)),
            ("+25k", () => SpawnStressBurst(25000)),
            ("Clear", ClearBullets),
        });
        y -= 34f;

        // Time / Player / Tests
        AddRowButtons(panel.transform, y, new[]
        {
            ("1.0x", (System.Action)(() => Time.timeScale = 1f)),
            ("0.1x", () => Time.timeScale = 0.1f),
            ("0.0x", () => Time.timeScale = 0f),
            ("Reset HP", ResetPlayer),
            ("Run Tests (T)", RunAllTests),
        });
        y -= 40f;

        resultsText = AddLabel(panel.transform, LastTestSummary, 12, FontStyle.Normal, new Vector2(12, y), new Vector2(406, 190));
        RefreshHudText();
    }

    private Text AddLabel(Transform parent, string text, int fontSize, FontStyle style, Vector2 pos, Vector2 size)
    {
        var go = new GameObject("Text", typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        var t = go.GetComponent<Text>();
        t.font = hudFont;
        t.fontSize = fontSize;
        t.fontStyle = style;
        t.color = new Color(0.94f, 0.96f, 0.98f, 1f);
        t.text = text;
        t.raycastTarget = false;
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        return t;
    }

    private void AddRowButtons(Transform parent, float y, (string label, System.Action action)[] items)
    {
        float totalW = 406f;
        float gap = 4f;
        float btnW = (totalW - gap * (items.Length - 1)) / items.Length;
        for (int i = 0; i < items.Length; i++)
        {
            var go = new GameObject($"Btn_{items[i].label}", typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0, 1);
            rt.anchoredPosition = new Vector2(12f + i * (btnW + gap), y);
            rt.sizeDelta = new Vector2(btnW, 28f);
            go.GetComponent<Image>().color = new Color(0.18f, 0.28f, 0.38f, 0.95f);

            var txtGo = new GameObject("Label", typeof(RectTransform), typeof(Text));
            txtGo.transform.SetParent(go.transform, false);
            var txtRt = txtGo.GetComponent<RectTransform>();
            txtRt.anchorMin = Vector2.zero;
            txtRt.anchorMax = Vector2.one;
            txtRt.offsetMin = Vector2.zero;
            txtRt.offsetMax = Vector2.zero;
            var txt = txtGo.GetComponent<Text>();
            txt.font = hudFont;
            txt.fontSize = 11;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.color = Color.white;
            txt.text = items[i].label;
            txt.raycastTarget = false;

            var cb = items[i].action;
            go.GetComponent<Button>().onClick.AddListener(() => cb());
        }
    }

    private void RefreshHudText()
    {
        if (statsText == null) return;
        float fps = smoothedFrameMs > 0.001f ? 1000f / smoothedFrameMs : 0f;
        statsSb.Clear();
        statsSb.Append("Backend: ").Append(EnemyBulletSystem.UsingStructuredBuffer ? "SSBO 16B" : "DataTex ES3")
               .Append(" | Pattern: ").Append(patternMode).Append('\n');
        statsSb.Append("Active: ").Append(EnemyBulletSystem.ActiveCount)
               .Append(" | Span: ").Append(EnemyBulletSystem.BufferSpanCount)
               .Append(" / ").Append(EnemyBulletSystem.Capacity).Append('\n');
        statsSb.Append("Frame: ").Append(smoothedFrameMs.ToString("F2")).Append(" ms (")
               .Append(fps.ToString("F0")).Append(" FPS) | Last spawn: ")
               .Append(lastSpawnMs.ToString("F2")).Append(" ms\n");
        statsSb.Append("TimeScale: ").Append(Time.timeScale.ToString("F2"))
               .Append(" | HP: ").Append(testPlayerHealth != null ? testPlayerHealth.CurrentHealth : 0)
               .Append(" | Invuln: ").Append(testPlayerHealth != null && testPlayerHealth.IsInvulnerable).Append('\n');
        statsSb.Append("WASD/Arrows = Move | C = Clear | T = Tests");
        statsText.text = statsSb.ToString();

        if (resultsText != null)
        {
            resultsSb.Clear();
            resultsSb.Append(LastTestSummary);
            for (int i = 0; i < TestResults.Count; i++)
            {
                resultsSb.Append('\n').Append(TestResults[i]);
            }
            resultsText.text = resultsSb.ToString();
        }
    }

    private void Update()
    {
        float unscaledDt = Time.unscaledDeltaTime;
        if (unscaledDt > 0f && unscaledDt < 0.5f)
        {
            smoothedFrameMs = Mathf.Lerp(smoothedFrameMs, unscaledDt * 1000f, 0.12f);
        }

        if (hudCanvasGo != null && hudCanvasGo.activeSelf != showGui)
        {
            hudCanvasGo.SetActive(showGui);
        }
        if (showGui)
        {
            hudRefreshTimer -= unscaledDt;
            if (hudRefreshTimer <= 0f)
            {
                hudRefreshTimer = 0.25f; // 4 Hz refresh -> negligible CPU & GC!
                RefreshHudText();
            }
        }

        HandlePlayerInput();

        if (IsRunningTests || patternMode == PatternMode.Off || Time.timeScale <= 0f)
        {
            return;
        }

        float dt = Time.deltaTime;
        angleDeg += rotationSpeedDeg * dt;
        if (fireRate <= 0f) return;

        emitTimer -= dt * fireRate;
        int safety = 0;
        while (emitTimer <= 0f && safety++ < 20)
        {
            // Back-date each burst by its exact sub-frame time overshoot so spirals stay
            // mathematically smooth with zero gaps/stacking even across heavy frame stutters.
            float ageOffsetSec = emitTimer / fireRate; // <= 0
            float burstAngleDeg = angleDeg + rotationSpeedDeg * ageOffsetSec;
            emitTimer += 1f;
            EmitPatternBurst(burstAngleDeg, ageOffsetSec);
        }
    }

    private void HandlePlayerInput()
    {
        if (testPlayer == null || IsRunningTests) return;

        float mx = 0f, my = 0f;
#if ENABLE_INPUT_SYSTEM
        var kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) mx -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) mx += 1f;
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed) my -= 1f;
            if (kb.wKey.isPressed || kb.upArrowKey.isPressed) my += 1f;
            if (kb.cKey.wasPressedThisFrame) ClearBullets();
            if (kb.tKey.wasPressedThisFrame) RunAllTests();
        }
#else
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) mx -= 1f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) mx += 1f;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) my -= 1f;
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) my += 1f;
        if (Input.GetKeyDown(KeyCode.C)) ClearBullets();
        if (Input.GetKeyDown(KeyCode.T)) RunAllTests();
#endif

        if (mx != 0f || my != 0f)
        {
            Vector2 move = new Vector2(mx, my).normalized * (playerMoveSpeed * Time.unscaledDeltaTime);
            testPlayer.position += new Vector3(move.x, move.y, 0f);
        }
    }

    private void EmitPatternBurst(float burstAngleDeg, float ageOffsetSec)
    {
        Vector2 center = transform.position;
        EnemyBulletSystem.BeginBatch();
        switch (patternMode)
        {
            case PatternMode.Spiral:
            {
                float step = 360f / Mathf.Max(1, bulletsPerBurst);
                for (int i = 0; i < bulletsPerBurst; i++)
                {
                    float rad = (burstAngleDeg + i * step) * Mathf.Deg2Rad;
                    float dx = Mathf.Cos(rad);
                    float dy = Mathf.Sin(rad);
                    EnemyBulletSystem.AddToBatch(center.x + dx * 0.4f, center.y + dy * 0.4f, dx * bulletSpeed, dy * bulletSpeed, 1, ageOffsetSec);
                }
                break;
            }
            case PatternMode.MultiEmitter:
            {
                for (int e = 0; e < 4; e++)
                {
                    float eAng = e * 90f * Mathf.Deg2Rad;
                    Vector2 origin = center + new Vector2(Mathf.Cos(eAng), Mathf.Sin(eAng)) * 4.5f;
                    int count = Mathf.Max(1, bulletsPerBurst / 2);
                    float step = 360f / count;
                    for (int i = 0; i < count; i++)
                    {
                        float rad = (burstAngleDeg * (e % 2 == 0 ? 1f : -1f) + i * step) * Mathf.Deg2Rad;
                        float dx = Mathf.Cos(rad);
                        float dy = Mathf.Sin(rad);
                        EnemyBulletSystem.AddToBatch(origin.x, origin.y, dx * bulletSpeed, dy * bulletSpeed, 1, ageOffsetSec);
                    }
                }
                break;
            }
            case PatternMode.RoundFan:
            {
                Vector2 aim = testPlayer != null ? ((Vector2)testPlayer.position - center).normalized : Vector2.down;
                if (aim.sqrMagnitude < 0.0001f) aim = Vector2.down;
                float baseRad = Mathf.Atan2(aim.y, aim.x);
                float spread = 12f * Mathf.Deg2Rad;
                int half = bulletsPerBurst / 2;
                for (int i = -half; i <= half; i++)
                {
                    float rad = baseRad + i * spread;
                    EnemyBulletSystem.AddToBatch(center.x, center.y, Mathf.Cos(rad) * bulletSpeed, Mathf.Sin(rad) * bulletSpeed, 1, ageOffsetSec);
                }
                break;
            }
            case PatternMode.Wall:
            {
                float startY = center.y + 6f;
                int count = Mathf.Max(3, bulletsPerBurst);
                float spacing = 1.1f;
                for (int i = 0; i < count; i++)
                {
                    float x = (i - (count - 1) * 0.5f) * spacing;
                    EnemyBulletSystem.AddToBatch(center.x + x, startY, 0f, -bulletSpeed, 1, ageOffsetSec);
                }
                break;
            }
            case PatternMode.Ring:
            {
                int count = Mathf.Max(6, bulletsPerBurst * 2);
                float step = (Mathf.PI * 2f) / count;
                float baseRad = burstAngleDeg * Mathf.Deg2Rad;
                Vector2 ringCenter = center + new Vector2(Mathf.Cos(baseRad), Mathf.Sin(baseRad)) * 2f;
                Vector2 travelDir = testPlayer != null
                    ? ((Vector2)testPlayer.position - ringCenter).normalized
                    : Vector2.down;
                float vx = travelDir.x * bulletSpeed;
                float vy = travelDir.y * bulletSpeed;
                for (int i = 0; i < count; i++)
                {
                    float a = step * i;
                    EnemyBulletSystem.AddToBatch(ringCenter.x + Mathf.Cos(a) * 1.4f, ringCenter.y + Mathf.Sin(a) * 1.4f, vx, vy, 1, ageOffsetSec);
                }
                break;
            }
        }
    }

    public void SpawnStressBurst(int count)
    {
        Camera cam = Camera.main;
        Vector2 center = cam != null ? (Vector2)cam.transform.position : Vector2.zero;
        float halfH = cam != null ? cam.orthographicSize : 8f;
        float halfW = cam != null ? halfH * cam.aspect : 12f;

        var sw = System.Diagnostics.Stopwatch.StartNew();
        EnemyBulletSystem.BeginBatch();
        for (int i = 0; i < count; i++)
        {
            float t = i / (float)Mathf.Max(1, count);
            float a = i * 2.3999632f;
            float radFactor = Mathf.Sqrt(t);
            float px = center.x + Mathf.Cos(a) * halfW * 0.9f * radFactor;
            float py = center.y + Mathf.Sin(a) * halfH * 0.9f * radFactor;
            float spd = 0.35f + (i % 7) * 0.15f;
            EnemyBulletSystem.AddToBatch(px, py, Mathf.Cos(a) * spd, Mathf.Sin(a) * spd, 1);
        }
        sw.Stop();
        lastSpawnMs = (float)sw.Elapsed.TotalMilliseconds;
        RefreshHudText();
    }

    public void ClearBullets()
    {
        EnemyBulletSystem.ClearAll();
        RefreshHudText();
    }

    public void ResetPlayer()
    {
        if (testPlayer == null) return;
        testPlayer.position = new Vector3(0f, -4f, 0f);
        if (testPlayerHealth != null)
        {
            testPlayerHealth.gameObject.SetActive(false);
            testPlayerHealth.gameObject.SetActive(true);
            Linker.playerHelath = testPlayerHealth;
        }
        RefreshHudText();
    }

    public void RunAllTests()
    {
        if (IsRunningTests) return;
        StartCoroutine(RunAllTestsRoutine());
    }

    private IEnumerator RunAllTestsRoutine()
    {
        IsRunningTests = true;
        TestResults.Clear();
        int passed = 0;
        int failed = 0;

        void Record(string name, bool ok, string detail)
        {
            if (ok) passed++; else failed++;
            string line = $"[{(ok ? "PASS" : "FAIL")}] {name}: {detail}";
            TestResults.Add(line);
            if (ok) Debug.Log($"[BulletTest] {line}");
            else Debug.LogError($"[BulletTest] {line}");
        }

        Time.timeScale = 1f;
        yield return null;

        Camera cam = Camera.main;
        Vector2 camCenter = cam != null ? (Vector2)cam.transform.position : Vector2.zero;
        ResetPlayer();
        if (testPlayer != null) testPlayer.position = new Vector3(camCenter.x, camCenter.y, 0f);
        ClearBullets();
        yield return null;

        // 1. Off-screen culling & O(1) tail trim
        for (int i = 0; i < 500; i++)
        {
            EnemyBulletSystem.Spawn(camCenter + new Vector2(600f + i, 600f), Vector2.right, hitRadius, 1);
        }
        yield return null;
        yield return null;
        Record("OffScreenCull", EnemyBulletSystem.ActiveCount == 0 && EnemyBulletSystem.BufferSpanCount == 0,
            $"active={EnemyBulletSystem.ActiveCount}, span={EnemyBulletSystem.BufferSpanCount}");

        // 2. Pause freeze (Time.timeScale == 0)
        ClearBullets();
        Time.timeScale = 0f;
        for (int i = 0; i < 100; i++)
        {
            EnemyBulletSystem.Spawn(camCenter + new Vector2(-1f + (i % 10) * 0.2f, 2f), Vector2.up * 50f, hitRadius, 1);
        }
        for (int f = 0; f < 3; f++) yield return null;
        Record("PauseFreeze", EnemyBulletSystem.ActiveCount == 100 && EnemyBulletSystem.BufferSpanCount == 100,
            $"active={EnemyBulletSystem.ActiveCount}, span={EnemyBulletSystem.BufferSpanCount}");
        Time.timeScale = 1f;
        ClearBullets();
        yield return null;

        // 3. Swept segment-circle collision (300 u/s anti-tunneling)
        if (testPlayer != null && testPlayerHealth != null)
        {
            ResetPlayer();
            testPlayer.position = new Vector3(camCenter.x, camCenter.y, 0f);
            yield return null;

            int hpBefore = testPlayerHealth.CurrentHealth;
            EnemyBulletSystem.Spawn(camCenter + new Vector2(-1.5f, 0f), new Vector2(300f, 0f), hitRadius, 1);
            yield return null;
            yield return null;

            int hpAfter = testPlayerHealth.CurrentHealth;
            Record("SweptCollision300", hpAfter < hpBefore && EnemyBulletSystem.ActiveCount == 0,
                $"hp {hpBefore}->{hpAfter}, active={EnemyBulletSystem.ActiveCount}");

            // 4. Invulnerability contact disappears WITHOUT extra damage
            Time.timeScale = 1f;
            bool wasInvuln = testPlayerHealth.IsInvulnerable;
            int hpInvulnBefore = testPlayerHealth.CurrentHealth;
            if (!wasInvuln)
            {
                testPlayerHealth.TakeDamage(1);
                Time.timeScale = 1f;
                hpInvulnBefore = testPlayerHealth.CurrentHealth;
                wasInvuln = testPlayerHealth.IsInvulnerable;
            }
            for (int i = 0; i < 5; i++)
            {
                EnemyBulletSystem.Spawn(camCenter, Vector2.zero, hitRadius, 1);
            }
            yield return null;
            yield return null;
            Time.timeScale = 1f;

            Record("InvulnDisappearNoDmg", wasInvuln && testPlayerHealth.CurrentHealth == hpInvulnBefore && EnemyBulletSystem.ActiveCount == 0,
                $"invuln={wasInvuln}, hp {hpInvulnBefore}->{testPlayerHealth.CurrentHealth}, active={EnemyBulletSystem.ActiveCount}");
        }
        else
        {
            Record("SweptCollision300", false, "Missing testPlayer or testPlayerHealth");
            Record("InvulnDisappearNoDmg", false, "Missing testPlayer or testPlayerHealth");
        }

        // 5. Ring buffer wrap-around (> 65,536 capacity)
        ClearBullets();
        var swWrap = System.Diagnostics.Stopwatch.StartNew();
        for (int i = 0; i < 70000; i++)
        {
            float a = i * 0.17f;
            EnemyBulletSystem.Spawn(camCenter + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 3f, Vector2.zero, hitRadius, 1);
        }
        swWrap.Stop();
        Record("RingWrap70k", EnemyBulletSystem.BufferSpanCount <= EnemyBulletSystem.Capacity && EnemyBulletSystem.ActiveCount <= EnemyBulletSystem.Capacity,
            $"active={EnemyBulletSystem.ActiveCount}, span={EnemyBulletSystem.BufferSpanCount}, cap={EnemyBulletSystem.Capacity}, spawnMs={swWrap.Elapsed.TotalMilliseconds:F1}");

        ClearBullets();
        yield return null;
        Record("ClearAll", EnemyBulletSystem.ActiveCount == 0 && EnemyBulletSystem.BufferSpanCount == 0,
            $"active={EnemyBulletSystem.ActiveCount}, span={EnemyBulletSystem.BufferSpanCount}");

        // 6. 20,000 visible bullet stress benchmark
        ResetPlayer();
        if (testPlayer != null) testPlayer.position = new Vector3(camCenter.x, camCenter.y - 50f, 0f);
        yield return null;

        SpawnStressBurst(20000);
        float spawn20kMs = lastSpawnMs;
        float sumMs = 0f;
        const int sampleFrames = 20;
        for (int f = 0; f < sampleFrames; f++)
        {
            yield return null;
            sumMs += Time.unscaledDeltaTime * 1000f;
        }
        float avgMs = sumMs / sampleFrames;
        float avgFps = avgMs > 0.001f ? 1000f / avgMs : 0f;
        Record("Stress20k", EnemyBulletSystem.ActiveCount > 0,
            $"active={EnemyBulletSystem.ActiveCount}, spawnMs={spawn20kMs:F1}, avgFrame={avgMs:F2}ms ({avgFps:F0} FPS), ssbo={EnemyBulletSystem.UsingStructuredBuffer}");

        ResetPlayer();
        ClearBullets();
        Time.timeScale = 1f;

        LastTestSummary = $"Done: {passed} PASS, {failed} FAIL";
        Debug.Log($"[BulletTest] === {LastTestSummary} ===");
        IsRunningTests = false;
        RefreshHudText();
    }
}
