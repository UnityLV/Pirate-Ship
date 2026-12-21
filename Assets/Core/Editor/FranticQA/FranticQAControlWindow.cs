#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Dockable studio QA Control Center for Frantic Frigates.
/// Open via Tools -> Frantic Frigates -> QA Control Center (Ctrl+Shift+Q).
/// </summary>
public class FranticQAControlWindow : EditorWindow
{
    private static readonly string[] Tabs = { "Overview", "Player", "Bosses", "Medals", "Tests" };
    private int currentTab;
    private Vector2 scrollPos;
    private string medalFilter = "";
    private bool showOnlyLockedMedals;
    private int customCoins = 250;
    private int customLoop = 2;

    private List<FranticQACore.CheckResult> lastAuditResults = new();
    private List<FranticQACore.CheckResult> lastSmokeResults = new();

    private double nextRepaintTime;

    [MenuItem("Tools/Frantic Frigates/QA Control Center %#q")]
    public static void Open()
    {
        var w = GetWindow<FranticQAControlWindow>("Frantic QA");
        w.minSize = new Vector2(420f, 540f);
        w.Show();
    }

    private void OnInspectorUpdate()
    {
        if (EditorApplication.isPlaying && EditorApplication.timeSinceStartup >= nextRepaintTime)
        {
            nextRepaintTime = EditorApplication.timeSinceStartup + 0.15;
            Repaint();
        }
    }

    private void OnGUI()
    {
        DrawHeaderBar();

        if (FranticQACore.GodModeEnabled)
        {
            EditorGUILayout.HelpBox("GOD MODE ACTIVE — Player damage is automatically healed.", MessageType.Warning);
        }

        currentTab = GUILayout.Toolbar(currentTab, Tabs, GUILayout.Height(26f));
        EditorGUILayout.Space(6f);

        scrollPos = EditorGUILayout.BeginScrollView(scrollPos);
        switch (currentTab)
        {
            case 0: DrawOverviewTab(); break;
            case 1: DrawPlayerShopTab(); break;
            case 2: DrawBossesWavesTab(); break;
            case 3: DrawMedalsSavesTab(); break;
            case 4: DrawAuditTestsTab(); break;
        }
        EditorGUILayout.EndScrollView();
    }

    private void DrawHeaderBar()
    {
        using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
        {
            string sceneName = EditorSceneManager.GetActiveScene().name;
            GUILayout.Label($"Frantic QA  |  {sceneName}", EditorStyles.boldLabel);
            GUILayout.FlexibleSpace();
            GUI.color = EditorApplication.isPlaying ? new Color(0.45f, 1f, 0.55f) : new Color(0.85f, 0.85f, 0.85f);
            GUILayout.Label(EditorApplication.isPlaying ? "● PLAY MODE" : "○ EDIT MODE", EditorStyles.miniBoldLabel);
            GUI.color = Color.white;
        }
    }

    // ------------------------------------------------------------------
    // Tab 1: Overview & Presets
    // ------------------------------------------------------------------
    private void DrawOverviewTab()
    {
        EditorGUILayout.LabelField("Playtest Presets (One-Click)", EditorStyles.boldLabel);
        using (new EditorGUI.DisabledScope(!EditorApplication.isPlaying))
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Fresh Run\n(Lv.1, $0, 3 HP)", GUILayout.Height(38f))) FranticQACore.ApplyPresetFreshRun();
                if (GUILayout.Button("Mid-Game\n(Lv.3, $600, Pre-B2)", GUILayout.Height(38f))) FranticQACore.ApplyPresetMidGame();
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Late-Game\n(Lv.5, $1800, Pre-B3)", GUILayout.Height(38f))) FranticQACore.ApplyPresetLateGame();
                if (GUILayout.Button("NG+ Loop 2\n(Mini-Boss + Sharks)", GUILayout.Height(38f))) FranticQACore.ApplyPresetNgPlusStress();
            }
        }

        EditorGUILayout.Space(8f);
        EditorGUILayout.LabelField("Time Scale & Flow", EditorStyles.boldLabel);
        using (new EditorGUI.DisabledScope(!EditorApplication.isPlaying))
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                DrawTimeScaleButton("0x", 0f);
                DrawTimeScaleButton("0.25x", 0.25f);
                DrawTimeScaleButton("0.5x", 0.5f);
                DrawTimeScaleButton("1x", 1f);
                DrawTimeScaleButton("2x", 2f);
                DrawTimeScaleButton("4x", 4f);
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Skip Guide")) FranticQACore.SkipGuide();
                if (GUILayout.Button("Toggle Shop / Menu")) FranticQACore.ToggleShopMenu();
            }
            FranticQAOverlay.ShowOverlay = EditorGUILayout.ToggleLeft("Show floating 'QA' button inside Game view", FranticQAOverlay.ShowOverlay);
        }

        EditorGUILayout.Space(8f);
        EditorGUILayout.LabelField("Live Telemetry", EditorStyles.boldLabel);
        if (!EditorApplication.isPlaying)
        {
            EditorGUILayout.HelpBox("Enter Play Mode to view live telemetry and run playtest presets.\nUse the 'Audit & Tests' tab in Edit Mode anytime.", MessageType.Info);
            return;
        }

        using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
        {
            DrawKV("Time Scale", $"{Time.timeScale:0.##}x");
            DrawKV("Player HP", Linker.playerHelath != null
                ? $"{Linker.playerHelath.CurrentHealth} / {Linker.playerHelath.maxHealth} {(Linker.playerHelath.IsInvulnerable ? "[INVULN]" : "")}"
                : "N/A");
            if (Linker.userData != null)
            {
                DrawKV("Cash / Starting Gold", $"${Linker.userData.coins:N0}  /  ${UserData.startingGold:N0}");
                DrawKV("Ship Level / Boss Prog", $"Lv.{Linker.userData.ShipLevel}  /  Stock {Linker.userData.BossProgressionLevel}");
                DrawKV("High Score / All-Time", $"${UserData.hightScore:N0}  /  ${UserData.coinsAllTime:N0}");
            }
            DrawKV("Current Loop", Linker.bossSpawner != null ? $"{Linker.bossSpawner.CurrentLoop}" : "N/A");
            DrawKV("Boss Timer Progress", Linker.bossTimer != null ? $"{Linker.bossTimer.ProgressNormalized * 100f:0}%" : "N/A");

            if (Boss.Current != null && Boss.Current.TryGetComponent(out Health bh))
            {
                DrawKV("Active Boss", $"{Boss.Current.name}  ({bh.CurrentHealth} / {bh.maxHealth}, {bh.healthNormalize * 100f:0}%)");
            }
            else
            {
                DrawKV("Active Boss", "None");
            }

            DrawKV("Enemies / Coins", $"{Linker.enemyCollection?.Count ?? 0}  /  {Coin.ActiveCoins.Count}");
            if (Linker.coinMagnet != null)
            {
                DrawKV("Magnet Radius / Force", $"{Linker.coinMagnet.Radius}  /  {Linker.coinMagnet.force:0.#}");
            }
            DrawKV("Loot Bonus / Mult", $"+{CoinDropSource.extraCoins}  /  ×{CoinDropSource.lootMultiplier:0.##}");
            if (AchievementManager.This?.definitions != null)
            {
                int unlocked = AchievementManager.This.definitions.Count(d => d != null && d.State.unlocked);
                DrawKV("Medals Unlocked", $"{unlocked} / {AchievementManager.This.definitions.Length}");
            }
        }
    }

    private void DrawTimeScaleButton(string label, float scale)
    {
        bool active = Mathf.Approximately(Time.timeScale, scale);
        GUI.color = active ? new Color(0.55f, 0.9f, 1f) : Color.white;
        if (GUILayout.Button(label)) FranticQACore.SetTimeScale(scale);
        GUI.color = Color.white;
    }

    // ------------------------------------------------------------------
    // Tab 2: Player & Shop
    // ------------------------------------------------------------------
    private void DrawPlayerShopTab()
    {
        using (new EditorGUI.DisabledScope(!EditorApplication.isPlaying))
        {
            EditorGUILayout.LabelField("Survivability & Cheats", EditorStyles.boldLabel);
            bool god = EditorGUILayout.ToggleLeft("God Mode (Auto-heal to Max HP)", FranticQACore.GodModeEnabled);
            if (god != FranticQACore.GodModeEnabled) FranticQACore.SetGodMode(god);

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Full Heal")) FranticQACore.FullHealPlayer();
                if (GUILayout.Button("-1 HP")) FranticQACore.DamagePlayer(1);
                if (GUILayout.Button("+1 Max HP")) FranticQACore.AddMaxHp(1);
                if (GUILayout.Button("Kill Player")) FranticQACore.KillPlayer();
            }

            EditorGUILayout.Space(8f);
            EditorGUILayout.LabelField("Ship Level (Slots + Hull HP + View)", EditorStyles.boldLabel);
            using (new EditorGUILayout.HorizontalScope())
            {
                for (int lv = 1; lv <= UserData.ShipMaxLevel; lv++)
                {
                    bool active = Linker.userData != null && Linker.userData.ShipLevel == lv;
                    GUI.color = active ? new Color(0.55f, 1f, 0.65f) : Color.white;
                    if (GUILayout.Button($"Lv.{lv}")) FranticQACore.SetShipLevel(lv, resetHealthToBase: true);
                    GUI.color = Color.white;
                }
            }

            EditorGUILayout.Space(8f);
            EditorGUILayout.LabelField("Economy & Shop Stock", EditorStyles.boldLabel);
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("+$100")) FranticQACore.AddCoins(100);
                if (GUILayout.Button("+$500")) FranticQACore.AddCoins(500);
                if (GUILayout.Button("+$2,000")) FranticQACore.AddCoins(2000);
                if (GUILayout.Button("Set $0")) FranticQACore.SetCoins(0);
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                customCoins = EditorGUILayout.IntField("Custom $", customCoins);
                if (GUILayout.Button("Add", GUILayout.Width(60f))) FranticQACore.AddCoins(customCoins);
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Unlock All Stock")) FranticQACore.SetBossProgressionLevel(4);
                if (GUILayout.Button("Lock Stock (Lv.0)")) FranticQACore.SetBossProgressionLevel(0);
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Equip Max Build (Tier 5)")) { FranticQACore.SetShipLevel(5); FranticQACore.EquipItemsForTier(4, 5); }
                if (GUILayout.Button("Clear Gear")) FranticQACore.ClearEquipment();
            }

            EditorGUILayout.Space(8f);
            EditorGUILayout.LabelField("Pickups Near Player", EditorStyles.boldLabel);
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Spawn Gold Chest")) FranticQACore.SpawnGoldChestNearPlayer();
                if (GUILayout.Button("Drop $50 Coins")) FranticQACore.DropCoinsNearPlayer(50);
                if (GUILayout.Button("Drop Heart")) FranticQACore.DropHeartNearPlayer();
            }
        }
    }

    // ------------------------------------------------------------------
    // Tab 3: Bosses & Waves
    // ------------------------------------------------------------------
    private void DrawBossesWavesTab()
    {
        using (new EditorGUI.DisabledScope(!EditorApplication.isPlaying))
        {
            EditorGUILayout.LabelField("Boss Control", EditorStyles.boldLabel);
            if (GUILayout.Button("Trigger Next Boss (Normal Arrival Sequence)", GUILayout.Height(28f)))
            {
                FranticQACore.TriggerNextBoss();
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Spawn Boss 1")) FranticQACore.SpawnBossDirect(0);
                if (GUILayout.Button("Spawn Boss 2")) FranticQACore.SpawnBossDirect(1);
                if (GUILayout.Button("Spawn Boss 3")) FranticQACore.SpawnBossDirect(2);
                if (GUILayout.Button("Spawn 3.1!")) FranticQACore.SpawnBossDirect(2, isSecret31: true);
            }

            using (new EditorGUI.DisabledScope(Boss.Current == null))
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    if (GUILayout.Button("-25% HP")) FranticQACore.DamageActiveBossPercent(0.25f);
                    if (GUILayout.Button("Phase 2 (65%)")) FranticQACore.SetActiveBossHealthPercent(0.65f);
                    if (GUILayout.Button("Phase 3 (32%)")) FranticQACore.SetActiveBossHealthPercent(0.32f);
                    if (GUILayout.Button("1 HP")) FranticQACore.SetActiveBossOneHp();
                    if (GUILayout.Button("Kill Boss")) FranticQACore.KillActiveBoss(true);
                }
            }

            EditorGUILayout.Space(8f);
            EditorGUILayout.LabelField("NG+ Loop Override", EditorStyles.boldLabel);
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Loop 1")) FranticQACore.SetLoop(1);
                if (GUILayout.Button("Loop 2")) FranticQACore.SetLoop(2);
                if (GUILayout.Button("Loop 3")) FranticQACore.SetLoop(3);
                customLoop = EditorGUILayout.IntField(customLoop, GUILayout.Width(48f));
                if (GUILayout.Button("Set")) FranticQACore.SetLoop(customLoop);
            }

            EditorGUILayout.Space(8f);
            EditorGUILayout.LabelField("Spawn Enemies & Cleanup", EditorStyles.boldLabel);
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("1 Shark")) FranticQACore.SpawnSharkWave(1);
                if (GUILayout.Button("5 Sharks")) FranticQACore.SpawnSharkWave(5);
                if (GUILayout.Button("3 Enemy")) FranticQACore.SpawnEnemyWave(3);
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("2 Medium")) FranticQACore.SpawnMediumWave(2);
                if (GUILayout.Button("1 Mini-Boss 1")) FranticQACore.SpawnMiniBoss(1);
                if (GUILayout.Button("3 Mini-Boss 1")) FranticQACore.SpawnMiniBoss(3);
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Kill All Enemies")) FranticQACore.ClearAllEnemies();
                if (GUILayout.Button("Clear Bullets")) FranticQACore.ClearAllBullets();
                if (GUILayout.Button("Clear Coins")) FranticQACore.ClearAllCoins();
            }

            EditorGUILayout.Space(8f);
            EditorGUILayout.LabelField("Live Spawners (DifficultySystem)", EditorStyles.boldLabel);
            var diff = UnityEngine.Object.FindAnyObjectByType<DifficultySystem>();
            if (diff != null && diff.components != null)
            {
                using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
                {
                    DrawKV("Difficulty Value", $"{diff.value:0.00}");
                    foreach (var c in diff.components)
                    {
                        var sp = c.spanwer;
                        if (sp == null) continue;
                        using (new EditorGUILayout.HorizontalScope())
                        {
                            sp.enabled = EditorGUILayout.ToggleLeft($"{c.name} (diff>={c.difficulty}, minLoop={sp.minLoop}, {sp.spawnInterval:0.#}s)", sp.enabled);
                        }
                    }
                }
            }
        }
    }

    // ------------------------------------------------------------------
    // Tab 4: Medals, Events & Saves
    // ------------------------------------------------------------------
    private void DrawMedalsSavesTab()
    {
        EditorGUILayout.LabelField("UI Notification Triggers (Instant Test)", EditorStyles.boldLabel);
        using (new EditorGUI.DisabledScope(!EditorApplication.isPlaying))
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("New Stock")) Event.ShopNewStockUnlocked?.Invoke(2);
                if (GUILayout.Button("Fake-Out Banner")) Event.BossFakeOutEnding?.Invoke();
                if (GUILayout.Button("Loop 1 Banner")) Event.LoopCompleted?.Invoke(1);
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Sample Medal Toast") && AchievementManager.This?.definitions?.Length > 0)
                {
                    Event.AchievementUnlocked?.Invoke(AchievementManager.This.definitions[0]);
                }
                if (GUILayout.Button("Trigger DeadScreen")) FranticQACore.KillPlayer();
            }
        }

        EditorGUILayout.Space(8f);
        EditorGUILayout.LabelField("Save Data & Snapshots", EditorStyles.boldLabel);
        using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
        {
            GUILayout.Label($"Persistent Path: {Application.persistentDataPath}", EditorStyles.wordWrappedMiniLabel);
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Save Snapshot")) FranticQACore.CaptureSaveSnapshot();
                using (new EditorGUI.DisabledScope(!FranticQACore.HasSnapshot))
                {
                    if (GUILayout.Button("Restore Snapshot")) FranticQACore.RestoreSaveSnapshot();
                }
                if (GUILayout.Button("Open Folder")) FranticQACore.OpenSaveFolder();
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Reset Progress") &&
                    EditorUtility.DisplayDialog("Reset Progress", "Delete progress.json and zero lifetime stats?", "Reset", "Cancel"))
                {
                    FranticQACore.ResetProgressOnly();
                }
                GUI.color = new Color(1f, 0.55f, 0.55f);
                if (GUILayout.Button("Erase All (Progress + Medals)") &&
                    EditorUtility.DisplayDialog("Erase All", "Delete progress.json AND achievements.json?", "Erase All", "Cancel"))
                {
                    FranticQACore.EraseAllData();
                }
                GUI.color = Color.white;
            }
        }

        EditorGUILayout.Space(8f);
        EditorGUILayout.LabelField("Medals Manager (24 Original Grid)", EditorStyles.boldLabel);
        using (new EditorGUILayout.HorizontalScope())
        {
            medalFilter = EditorGUILayout.TextField(medalFilter);
            showOnlyLockedMedals = GUILayout.Toggle(showOnlyLockedMedals, "Locked", "Button", GUILayout.Width(64f));
            using (new EditorGUI.DisabledScope(!EditorApplication.isPlaying))
            {
                if (GUILayout.Button("Unlock All", GUILayout.Width(76f))) FranticQACore.UnlockAllMedals();
            }
        }

        var defs = AchievementManager.This?.definitions;
        if (defs == null || defs.Length == 0)
        {
            var guids = AssetDatabase.FindAssets("t:AchievementDefinition");
            defs = guids
                .Select(g => AssetDatabase.LoadAssetAtPath<AchievementDefinition>(AssetDatabase.GUIDToAssetPath(g)))
                .Where(d => d != null && !string.IsNullOrWhiteSpace(d.Id))
                .OrderBy(d => d.Id)
                .ToArray();
        }

        foreach (var def in defs)
        {
            if (def == null) continue;
            bool unlocked = def.State.unlocked;
            if (showOnlyLockedMedals && unlocked) continue;
            if (!string.IsNullOrEmpty(medalFilter) &&
                !def.Id.Contains(medalFilter, StringComparison.OrdinalIgnoreCase) &&
                !(def.Title ?? "").Contains(medalFilter, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            using (new EditorGUILayout.HorizontalScope(EditorStyles.helpBox))
            {
                GUI.color = unlocked ? new Color(0.55f, 1f, 0.65f) : Color.white;
                GUILayout.Label(unlocked ? "✓" : "○", GUILayout.Width(18f));
                GUI.color = Color.white;
                GUILayout.Label($"{def.Id}  (${def.rewardStartCoins})", GUILayout.Width(185f));
                GUILayout.Label($"{def.State.progress}/{def.Target}", EditorStyles.miniLabel, GUILayout.Width(58f));
                GUILayout.FlexibleSpace();
                using (new EditorGUI.DisabledScope(!EditorApplication.isPlaying || unlocked))
                {
                    if (GUILayout.Button("Unlock", GUILayout.Width(58f))) FranticQACore.ForceUnlockMedal(def);
                }
                if (GUILayout.Button("Ping", GUILayout.Width(42f))) EditorGUIUtility.PingObject(def);
            }
        }
    }

    // ------------------------------------------------------------------
    // Tab 5: Project Audit & Live Smoke Tests
    // ------------------------------------------------------------------
    private void DrawAuditTestsTab()
    {
        using (new EditorGUILayout.HorizontalScope())
        {
            if (GUILayout.Button("Run Project Audit\n(Edit or Play Mode)", GUILayout.Height(36f)))
            {
                lastAuditResults = FranticQACore.RunProjectAudit();
            }
            using (new EditorGUI.DisabledScope(!EditorApplication.isPlaying))
            {
                if (GUILayout.Button("Run Live Smoke Tests\n(Play Mode Only)", GUILayout.Height(36f)))
                {
                    lastSmokeResults = FranticQACore.RunRuntimeSmokeTests();
                }
            }
        }

        if (lastAuditResults.Count > 0)
        {
            EditorGUILayout.Space(6f);
            DrawResultsList("Project Audit Results", lastAuditResults);
        }

        if (lastSmokeResults.Count > 0)
        {
            EditorGUILayout.Space(6f);
            DrawResultsList("Live Runtime Smoke Tests", lastSmokeResults);
        }
    }

    private static void DrawResultsList(string title, List<FranticQACore.CheckResult> results)
    {
        int pass = results.Count(r => r.Severity == FranticQACore.CheckSeverity.Pass);
        int warn = results.Count(r => r.Severity == FranticQACore.CheckSeverity.Warn);
        int fail = results.Count(r => r.Severity == FranticQACore.CheckSeverity.Fail);
        EditorGUILayout.LabelField($"{title} — {pass} PASS / {warn} WARN / {fail} FAIL", EditorStyles.boldLabel);

        foreach (var r in results)
        {
            using (new EditorGUILayout.HorizontalScope(EditorStyles.helpBox))
            {
                GUI.color = r.Severity switch
                {
                    FranticQACore.CheckSeverity.Pass => new Color(0.55f, 1f, 0.65f),
                    FranticQACore.CheckSeverity.Warn => new Color(1f, 0.85f, 0.4f),
                    _ => new Color(1f, 0.45f, 0.45f)
                };
                GUILayout.Label(r.Severity.ToString().ToUpper(), EditorStyles.boldLabel, GUILayout.Width(42f));
                GUI.color = Color.white;
                GUILayout.Label($"[{r.Category}] {r.Message}", EditorStyles.wordWrappedMiniLabel);
                if (r.Context != null && GUILayout.Button("Ping", GUILayout.Width(42f)))
                {
                    EditorGUIUtility.PingObject(r.Context);
                }
            }
        }
    }

    private static void DrawKV(string key, string value)
    {
        using (new EditorGUILayout.HorizontalScope())
        {
            GUILayout.Label(key, EditorStyles.miniLabel, GUILayout.Width(155f));
            GUILayout.Label(value, EditorStyles.boldLabel);
        }
    }
}
#endif
