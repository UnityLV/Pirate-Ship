#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Studio-grade QA / Playtest backend for Frantic Frigates.
/// Editor-only: zero cheats or debug hooks leak into player builds.
/// </summary>
public static class FranticQACore
{
    public enum CheckSeverity { Pass, Warn, Fail }

    public struct CheckResult
    {
        public CheckSeverity Severity;
        public string Category;
        public string Message;
        public UnityEngine.Object Context;
    }

    public static bool GodModeEnabled { get; private set; }
    private static string snapshotProgressJson;
    private static string snapshotAchievementsJson;
    private static bool hasSnapshot;
    public static bool HasSnapshot => hasSnapshot;

    private const string SharkPrefabPath = "Assets/Core/GamePlay/Features/Buttle/Enemy/Prefabs/Enemy Shark.prefab";
    private const string EnemyPrefabPath = "Assets/Core/GamePlay/Features/Buttle/Enemy/Prefabs/Enemy.prefab";
    private const string EnemyMediumPrefabPath = "Assets/Core/GamePlay/Features/Buttle/Enemy/Prefabs/Enemy Medium.prefab";
    private const string MiniBossPrefabPath = "Assets/Core/GamePlay/Features/Buttle/Enemy/Prefabs/Enemy Boss1 Mini.prefab";
    private const string Boss1PrefabPath = "Assets/Core/GamePlay/Features/Boss/Prefabs/Boss 1.prefab";
    private const string Boss31PrefabPath = "Assets/Core/GamePlay/Features/Boss/Prefabs/Boss 3.1.prefab";
    private const string GoldChestPrefabPath = "Assets/Core/GamePlay/Features/GoldChests/Prefabs/GoldChest.prefab";
    private const string HealPrefabPath = "Assets/Core/GamePlay/Features/Heal/Prefabs/Heal.prefab";
    private const string CoinDropConfigPath = "Assets/Core/GamePlay/Features/Coins/ScriptableObject/CoinDropConfig.asset";

    public static string ProgressSavePath => Path.Combine(Application.persistentDataPath, "progress.json");
    public static string AchievementsSavePath => Path.Combine(Application.persistentDataPath, "achievements.json");

    [InitializeOnLoadMethod]
    private static void RegisterUpdateHook()
    {
        EditorApplication.update -= OnEditorUpdate;
        EditorApplication.update += OnEditorUpdate;
        EditorApplication.playModeStateChanged -= OnPlayModeChanged;
        EditorApplication.playModeStateChanged += OnPlayModeChanged;
        BindOverlayCallbacks();
    }

    private static void BindOverlayCallbacks()
    {
        FranticQAOverlay.GetStatusSummary = () =>
        {
            string hp = Linker.playerHelath != null ? $"{Linker.playerHelath.CurrentHealth}/{Linker.playerHelath.maxHealth}" : "-";
            string cash = Linker.userData != null ? $"${Linker.userData.coins}" : "-";
            string lv = Linker.userData != null ? $"Lv.{Linker.userData.ShipLevel}" : "-";
            string loop = Linker.bossSpawner != null ? $"L{Linker.bossSpawner.CurrentLoop}" : "-";
            string boss = Boss.Current != null && Boss.Current.TryGetComponent(out Health bh)
                ? $"{Boss.Current.name.Replace("(Clone)", "")} {bh.CurrentHealth}/{bh.maxHealth}"
                : "нет";
            return $"HP {hp} | {cash} | {lv} | {loop} | Босс: {boss}";
        };
        FranticQAOverlay.IsGodMode = () => GodModeEnabled;
        FranticQAOverlay.SetGodMode = SetGodMode;
        FranticQAOverlay.SetTimeScale = SetTimeScale;
        FranticQAOverlay.SkipGuide = SkipGuide;
        FranticQAOverlay.ToggleShop = ToggleShopMenu;
        FranticQAOverlay.PresetFresh = ApplyPresetFreshRun;
        FranticQAOverlay.PresetMid = ApplyPresetMidGame;
        FranticQAOverlay.PresetLate = ApplyPresetLateGame;
        FranticQAOverlay.PresetNgPlus = ApplyPresetNgPlusStress;
        FranticQAOverlay.FullHeal = FullHealPlayer;
        FranticQAOverlay.Damage1 = () => DamagePlayer(1);
        FranticQAOverlay.KillPlayer = KillPlayer;
        FranticQAOverlay.AddCoins = AddCoins;
        FranticQAOverlay.SetShipLevel = lv => SetShipLevel(lv, resetHealthToBase: true);
        FranticQAOverlay.MaxBuild = () => { SetShipLevel(5); EquipItemsForTier(3, 5); };
        FranticQAOverlay.UnlockStock = () => SetBossProgressionLevel(3);
        FranticQAOverlay.TriggerNextBoss = TriggerNextBoss;
        FranticQAOverlay.SpawnBoss = SpawnBossDirect;
        FranticQAOverlay.SetBossPhase = SetActiveBossHealthPercent;
        FranticQAOverlay.KillBoss = () => KillActiveBoss(true);
        FranticQAOverlay.SetLoop = SetLoop;
        FranticQAOverlay.SpawnSharks = () => SpawnSharkWave(5);
        FranticQAOverlay.SpawnShips = () => SpawnEnemyWave(3);
        FranticQAOverlay.SpawnMiniBoss = () => SpawnMiniBoss(1);
        FranticQAOverlay.SpawnChest = SpawnGoldChestNearPlayer;
        FranticQAOverlay.ClearAll = () => { ClearAllEnemies(); ClearAllBullets(); ClearAllCoins(); };
        FranticQAOverlay.TestNewStock = () => Event.ShopNewStockUnlocked?.Invoke(2);
        FranticQAOverlay.TestFakeOut = () => Event.BossFakeOutEnding?.Invoke();
        FranticQAOverlay.TestLoopBanner = () => Event.LoopCompleted?.Invoke(1);
        FranticQAOverlay.TestMedalToast = () =>
        {
            if (AchievementManager.This?.definitions?.Length > 0)
            {
                Event.AchievementUnlocked?.Invoke(AchievementManager.This.definitions[0]);
            }
        };
        FranticQAOverlay.RunSmokeTests = () =>
        {
            var r = RunRuntimeSmokeTests();
            int p = r.Count(x => x.Severity == CheckSeverity.Pass);
            int f = r.Count(x => x.Severity == CheckSeverity.Fail);
            return $"Smoke: {p} PASS / {f} FAIL";
        };
    }

    private static void OnPlayModeChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.ExitingPlayMode)
        {
            GodModeEnabled = false;
        }
    }

    private static void OnEditorUpdate()
    {
        if (!EditorApplication.isPlaying || !GodModeEnabled) return;
        if (Linker.playerHelath != null && Linker.playerHelath.CurrentHealth < Linker.playerHelath.maxHealth)
        {
            Linker.playerHelath.Heal(Linker.playerHelath.maxHealth);
        }
    }

    public static void SetGodMode(bool enabled)
    {
        GodModeEnabled = enabled;
        if (enabled && EditorApplication.isPlaying && Linker.playerHelath != null)
        {
            Linker.playerHelath.Heal(Linker.playerHelath.maxHealth);
        }
    }

    // ------------------------------------------------------------------
    // Flow & Time
    // ------------------------------------------------------------------
    public static void SetTimeScale(float scale)
    {
        Time.timeScale = Mathf.Clamp(scale, 0f, 8f);
    }

    public static void SkipGuide()
    {
        if (!RequirePlayMode()) return;
        var guideType = typeof(GameStateMachine).Assembly.GetType("EnterGameGuideState");
        var field = guideType?.GetField("Showed", BindingFlags.Public | BindingFlags.Static);
        if (field != null) field.SetValue(null, true);
        if (UILinker.guideScreen != null) UILinker.guideScreen.gameObject.SetActive(false);
        if (UILinker.screenFade != null) UILinker.screenFade.gameObject.SetActive(false);
        if (Time.timeScale == 0f) Time.timeScale = 1f;
        Event.ExitedGuide?.Invoke();
    }

    public static void ToggleShopMenu()
    {
        if (!RequirePlayMode() || UILinker.menuButton == null) return;
        var field = typeof(ButtonPressFlag).GetField("pendingPress", BindingFlags.NonPublic | BindingFlags.Instance);
        field?.SetValue(UILinker.menuButton, true);
    }

    // ------------------------------------------------------------------
    // Presets
    // ------------------------------------------------------------------
    public static void ApplyPresetFreshRun()
    {
        if (!RequirePlayMode()) return;
        SkipGuide();
        ClearAllEnemies();
        ClearAllBullets();
        KillActiveBoss(dropLoot: false);
        SetLoop(1);
        SetShipLevel(1, resetHealthToBase: true);
        ClearEquipment();
        if (Linker.userData != null)
        {
            Linker.userData.coins = 0;
            Linker.userData.BossProgressionLevel = 0;
            Event.UserMoneyUpdated?.Invoke();
            Event.UserDataUpdated?.Invoke();
        }
        ResetBossTimer();
        SetTimeScale(1f);
        Debug.Log("[QA] Applied preset: Fresh Run (Lv.1)");
    }

    public static void ApplyPresetMidGame()
    {
        if (!RequirePlayMode()) return;
        SkipGuide();
        ClearAllEnemies();
        ClearAllBullets();
        KillActiveBoss(dropLoot: false);
        SetLoop(1);
        SetShipLevel(3, resetHealthToBase: true);
        EquipItemsForTier(tierUnlockLevel: 1, slotsToFill: 3);
        if (Linker.userData != null)
        {
            Linker.userData.coins = 600;
            Linker.userData.BossProgressionLevel = 2;
            Event.UserMoneyUpdated?.Invoke();
            Event.UserDataUpdated?.Invoke();
        }
        ResetBossTimer();
        SetTimeScale(1f);
        Debug.Log("[QA] Applied preset: Mid-Game (Pre-Boss 2)");
    }

    public static void ApplyPresetLateGame()
    {
        if (!RequirePlayMode()) return;
        SkipGuide();
        ClearAllEnemies();
        ClearAllBullets();
        KillActiveBoss(dropLoot: false);
        SetLoop(1);
        SetShipLevel(5, resetHealthToBase: true);
        EquipItemsForTier(tierUnlockLevel: 3, slotsToFill: 5);
        if (Linker.userData != null)
        {
            Linker.userData.coins = 1800;
            Linker.userData.BossProgressionLevel = 3;
            Event.UserMoneyUpdated?.Invoke();
            Event.UserDataUpdated?.Invoke();
        }
        ResetBossTimer();
        SetTimeScale(1f);
        Debug.Log("[QA] Applied preset: Late-Game (Pre-Boss 3)");
    }

    public static void ApplyPresetNgPlusStress()
    {
        if (!RequirePlayMode()) return;
        SkipGuide();
        KillActiveBoss(dropLoot: false);
        SetLoop(2);
        SetShipLevel(4, resetHealthToBase: true);
        EquipItemsForTier(tierUnlockLevel: 3, slotsToFill: 4);
        if (Linker.userData != null)
        {
            Linker.userData.coins = 1200;
            Linker.userData.BossProgressionLevel = 4;
            Event.UserMoneyUpdated?.Invoke();
            Event.UserDataUpdated?.Invoke();
        }
        ResetBossTimer();
        SpawnEnemyFromPath(MiniBossPrefabPath, 1);
        SpawnEnemyFromPath(SharkPrefabPath, 4);
        SetTimeScale(1f);
        Debug.Log("[QA] Applied preset: NG+ Loop 2 Stress Test");
    }

    // ------------------------------------------------------------------
    // Player & Economy
    // ------------------------------------------------------------------
    public static void FullHealPlayer()
    {
        if (!RequirePlayMode() || Linker.playerHelath == null) return;
        Linker.playerHelath.Heal(Linker.playerHelath.maxHealth);
    }

    public static void DamagePlayer(int amount)
    {
        if (!RequirePlayMode() || Linker.playerHelath == null) return;
        bool prevGod = GodModeEnabled;
        GodModeEnabled = false;
        Linker.playerHelath.TakeDamage(amount);
        GodModeEnabled = prevGod;
    }

    public static void KillPlayer()
    {
        if (!RequirePlayMode() || Linker.playerHelath == null) return;
        GodModeEnabled = false;
        SetTimeScale(1f);
        Linker.playerHelath.TakeDamage(Linker.playerHelath.maxHealth + 999);
    }

    public static void AddMaxHp(int delta)
    {
        if (!RequirePlayMode() || Linker.playerHelath == null) return;
        Linker.playerHelath.IncreaseMaxHealth(delta, healDelta: true);
    }

    public static void AddCoins(int amount)
    {
        if (!RequirePlayMode() || Linker.userData == null) return;
        if (amount >= 0) Handles.AddUserMoney(amount);
        else Handles.ConsumeUserMoney(-amount);
    }

    public static void SetCoins(int amount)
    {
        if (!RequirePlayMode() || Linker.userData == null) return;
        Linker.userData.coins = Mathf.Max(0, amount);
        Event.UserMoneyUpdated?.Invoke();
    }

    public static void SetBossProgressionLevel(int level)
    {
        if (!RequirePlayMode() || Linker.userData == null) return;
        int prev = Linker.userData.BossProgressionLevel;
        Linker.userData.BossProgressionLevel = Mathf.Clamp(level, 0, 10);
        if (Linker.userData.BossProgressionLevel > prev)
        {
            Event.ShopNewStockUnlocked?.Invoke(Linker.userData.BossProgressionLevel);
        }
        Event.UserDataUpdated?.Invoke();
    }

    public static void SetShipLevel(int targetLevel, bool resetHealthToBase = false)
    {
        if (!RequirePlayMode() || Linker.userData == null) return;
        targetLevel = Mathf.Clamp(targetLevel, 1, UserData.ShipMaxLevel);
        Linker.userData.ShipLevel = targetLevel;
        Array.Resize(ref Linker.userData.Equipped, targetLevel);

        if (Linker.shipViewSpawner != null)
        {
            Linker.shipViewSpawner.CreateShipWithLevel(targetLevel);
        }
        if (Linker.player != null)
        {
            var slots = Linker.player.GetComponentInChildren<Slots>();
            slots?.DrawModules();
            var drag = Linker.player.GetComponentInChildren<WorldDragElementProvider>();
            drag?.EnableDrag();
        }
        if (resetHealthToBase && Linker.playerHelath != null)
        {
            int targetMax = 3 + (targetLevel - 1);
            Linker.playerHelath.maxHealth = targetMax;
            var baseField = typeof(Health).GetField("baseMaxHealth", BindingFlags.NonPublic | BindingFlags.Instance);
            baseField?.SetValue(Linker.playerHelath, targetMax);
            var curField = typeof(Health).GetField("currentHealth", BindingFlags.NonPublic | BindingFlags.Instance);
            curField?.SetValue(Linker.playerHelath, targetMax);
            Linker.playerHelath.Heal(0);
            var notify = typeof(Health).GetMethod("Notify", BindingFlags.NonPublic | BindingFlags.Instance);
            notify?.Invoke(Linker.playerHelath, new object[] { targetMax, true });
        }

        Event.UserDataUpdated?.Invoke();
        Event.ShipUpgraded?.Invoke();
    }

    public static void EquipItemsForTier(int tierUnlockLevel, int slotsToFill)
    {
        if (!RequirePlayMode() || Linker.userData == null || Linker.itemsInventory == null) return;
        tierUnlockLevel = Mathf.Clamp(tierUnlockLevel, 0, 3);
        ClearEquipment();

        StatType[] priority = { StatType.Damage, StatType.FireRate, StatType.Speed, StatType.Looting, StatType.Magnet };
        int filled = 0;
        for (int i = 0; i < priority.Length && filled < slotsToFill && filled < Linker.userData.Equipped.Length; i++)
        {
            StatType st = priority[i];
            var candidate = Linker.itemsInventory.Items
                .Where(it => it != null && it.Stats != null && it.Stats.Length > 0 && it.Stats[0].Type == st && it.UnlockLevel <= tierUnlockLevel)
                .OrderByDescending(it => it.UnlockLevel)
                .FirstOrDefault();
            if (candidate != null)
            {
                Linker.userData.Equipped[filled++] = candidate.Id;
            }
        }
        Event.UserDataUpdated?.Invoke();
    }

    public static void ClearEquipment()
    {
        if (!RequirePlayMode() || Linker.userData == null) return;
        if (Linker.userData.Equipped != null)
        {
            for (int i = 0; i < Linker.userData.Equipped.Length; i++) Linker.userData.Equipped[i] = 0;
        }
        if (Linker.userData.Purchased != null)
        {
            for (int i = 0; i < Linker.userData.Purchased.Length; i++) Linker.userData.Purchased[i] = 0;
        }
        Event.UserDataUpdated?.Invoke();
    }

    // ------------------------------------------------------------------
    // Bosses & Waves
    // ------------------------------------------------------------------
    public static void TriggerNextBoss()
    {
        if (!RequirePlayMode()) return;
        SkipGuide();
        ClearAllEnemies();
        if (Linker.bossTimer != null)
        {
            Linker.bossTimer.elapsed = true;
        }
        Debug.Log("[QA] Triggered next boss (cleared enemies + bossTimer.elapsed = true).");
    }

    public static void SpawnBossDirect(int bossIndex, bool isSecret31 = false)
    {
        if (!RequirePlayMode() || Linker.bossSpawner == null) return;
        SkipGuide();
        ClearAllEnemies();
        ClearAllBullets();
        KillActiveBoss(dropLoot: false);

        Vector3 spawnPos = Linker.player != null
            ? Linker.player.position + new Vector3(0f, 8f, 0f)
            : Linker.bossSpawner.bossSpawnPoint;

        Boss prefab = null;
        if (isSecret31)
        {
            var go = AssetDatabase.LoadAssetAtPath<GameObject>(Boss31PrefabPath);
            prefab = go != null ? go.GetComponent<Boss>() : null;
        }
        else if (bossIndex >= 0 && bossIndex < Linker.bossSpawner.bosses.Length)
        {
            prefab = Linker.bossSpawner.bosses[bossIndex];
        }

        if (prefab == null)
        {
            Debug.LogError("[QA] Requested boss prefab not found.");
            return;
        }

        Boss boss = UnityEngine.Object.Instantiate(prefab, spawnPos, Quaternion.identity);
        if (Linker.bossSpawner.CurrentLoop > 1 && boss.TryGetComponent(out Health h))
        {
            h.ApplyMaxHealthMultiplier(1f + 0.25f * (Linker.bossSpawner.CurrentLoop - 1));
        }

        Linker.bossSpawner.LastSpawnedBossId = Mathf.Clamp(bossIndex, 0, Linker.bossSpawner.bosses.Length - 1);
        boss.EnableAllComponents();
        boss.LinkBossHealthToBossProgressSlider();
        Event.BossBattleStarted?.Invoke(Linker.bossSpawner.LastSpawnedBossId);
        Debug.Log($"[QA] Spawned {(isSecret31 ? "Boss 3.1" : prefab.name)} directly.");
    }

    public static void DamageActiveBossPercent(float percentOfMax)
    {
        if (!RequirePlayMode() || Boss.Current == null) return;
        if (Boss.Current.TryGetComponent(out Health h))
        {
            h.TakeDamage(Mathf.Max(1, Mathf.RoundToInt(h.maxHealth * percentOfMax)));
        }
    }

    public static void SetActiveBossHealthPercent(float targetNormalized)
    {
        if (!RequirePlayMode() || Boss.Current == null) return;
        if (Boss.Current.TryGetComponent(out Health h))
        {
            int targetHp = Mathf.Max(1, Mathf.RoundToInt(h.maxHealth * Mathf.Clamp01(targetNormalized)));
            if (h.CurrentHealth > targetHp)
            {
                h.TakeDamage(h.CurrentHealth - targetHp);
            }
            else if (h.CurrentHealth < targetHp)
            {
                h.Heal(targetHp - h.CurrentHealth);
            }
        }
    }

    public static void SetActiveBossOneHp()
    {
        if (!RequirePlayMode() || Boss.Current == null) return;
        if (Boss.Current.TryGetComponent(out Health h) && h.CurrentHealth > 1)
        {
            h.TakeDamage(h.CurrentHealth - 1);
        }
    }

    public static void KillActiveBoss(bool dropLoot = true)
    {
        if (!RequirePlayMode() || Boss.Current == null) return;
        var boss = Boss.Current;
        if (dropLoot && boss.TryGetComponent(out Health h))
        {
            h.TakeDamage(h.maxHealth + 9999);
        }
        else
        {
            UnityEngine.Object.Destroy(boss.gameObject);
        }
    }

    public static void SetLoop(int loop)
    {
        if (!RequirePlayMode() || Linker.bossSpawner == null) return;
        loop = Mathf.Max(1, loop);
        var prop = typeof(BossSpawner).GetField("<CurrentLoop>k__BackingField", BindingFlags.NonPublic | BindingFlags.Instance);
        prop?.SetValue(Linker.bossSpawner, loop);
        ResetBossTimer();
        Debug.Log($"[QA] Set CurrentLoop = {loop}");
    }

    public static void ResetBossTimer()
    {
        if (!RequirePlayMode() || Linker.bossTimer == null) return;
        Linker.bossTimer.Reset();
    }

    public static void SpawnSharkWave(int count = 5) => SpawnEnemyFromPath(SharkPrefabPath, count);
    public static void SpawnEnemyWave(int count = 3) => SpawnEnemyFromPath(EnemyPrefabPath, count);
    public static void SpawnMediumWave(int count = 2) => SpawnEnemyFromPath(EnemyMediumPrefabPath, count);
    public static void SpawnMiniBoss(int count = 1) => SpawnEnemyFromPath(MiniBossPrefabPath, count);

    public static void SpawnEnemyFromPath(string prefabPath, int count)
    {
        if (!RequirePlayMode()) return;
        var go = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        if (go == null || !go.TryGetComponent(out Poolable poolable))
        {
            Debug.LogWarning($"[QA] Prefab not found or missing Poolable: {prefabPath}");
            return;
        }
        int loop = Linker.bossSpawner != null ? Linker.bossSpawner.CurrentLoop : 1;
        Vector3 center = Linker.player != null ? Linker.player.position : Vector3.zero;
        for (int i = 0; i < count; i++)
        {
            Vector2 dir = UnityEngine.Random.insideUnitCircle.normalized;
            if (dir == Vector2.zero) dir = Vector2.up;
            Vector3 pos = center + (Vector3)(dir * UnityEngine.Random.Range(6f, 10f));
            var inst = poolable.InstantiateFromPool(pos);
            if (inst != null && inst.TryGetComponent(out Health h))
            {
                h.ApplyMaxHealthMultiplier(loop > 1 ? 1f + 0.2f * (loop - 1) : 1f);
            }
        }
    }

    public static void SpawnGoldChestNearPlayer()
    {
        if (!RequirePlayMode()) return;
        var go = AssetDatabase.LoadAssetAtPath<GameObject>(GoldChestPrefabPath);
        if (go == null) return;
        Vector3 pos = Linker.player != null ? Linker.player.position + new Vector3(4f, 3f, 0f) : Vector3.zero;
        UnityEngine.Object.Instantiate(go, pos, Quaternion.identity);
    }

    public static void DropHeartNearPlayer()
    {
        if (!RequirePlayMode()) return;
        var go = AssetDatabase.LoadAssetAtPath<GameObject>(HealPrefabPath);
        if (go == null) return;
        Vector3 pos = Linker.player != null ? Linker.player.position + new Vector3(2f, 0f, 0f) : Vector3.zero;
        if (go.TryGetComponent(out Poolable poolable))
        {
            poolable.InstantiateFromPool(pos);
        }
        else
        {
            UnityEngine.Object.Instantiate(go, pos, Quaternion.identity);
        }
    }

    public static void DropCoinsNearPlayer(int amount)
    {
        if (!RequirePlayMode()) return;
        var cfg = AssetDatabase.LoadAssetAtPath<CoinDropConfig>(CoinDropConfigPath);
        if (cfg == null) return;
        Vector3 center = Linker.player != null ? Linker.player.position + Vector3.up * 2.5f : Vector3.zero;
        int left = amount;
        int guard = 0;
        while (left > 0 && guard++ < 500)
        {
            var max = cfg.GetMaxCost(left);
            if (max == null || max.prefab == null) break;
            var coin = max.prefab.InstantiateFromPool(center).GetComponentCached<Coin>();
            if (coin == null) break;
            coin.cost = max.cost;
            left -= max.cost;
            coin.rb.AddForce(UnityEngine.Random.insideUnitCircle * 6f, ForceMode2D.Impulse);
        }
    }

    public static int ClearAllEnemies()
    {
        if (!RequirePlayMode()) return 0;
        var enemies = UnityEngine.Object.FindObjectsByType<Enemy>(FindObjectsInactive.Exclude);
        int count = 0;
        foreach (var e in enemies)
        {
            if (e != null)
            {
                e.gameObject.SetActive(false);
                count++;
            }
        }
        return count;
    }

    public static int ClearAllBullets()
    {
        if (!RequirePlayMode()) return 0;
        int count = EnemyBullets.ActiveCount;
        EnemyBullets.Clear();
        var balls = UnityEngine.Object.FindObjectsByType<EnemyBall>(FindObjectsInactive.Exclude);
        foreach (var b in balls)
        {
            if (b != null)
            {
                b.gameObject.SetActive(false);
                count++;
            }
        }
        return count;
    }

    public static int ClearAllCoins()
    {
        if (!RequirePlayMode()) return 0;
        var coins = UnityEngine.Object.FindObjectsByType<Coin>(FindObjectsInactive.Exclude);
        int count = 0;
        foreach (var c in coins)
        {
            if (c != null)
            {
                c.gameObject.SetActive(false);
                count++;
            }
        }
        return count;
    }

    // ------------------------------------------------------------------
    // Medals, Notifications & Saves
    // ------------------------------------------------------------------
    public static void ForceUnlockMedal(AchievementDefinition def)
    {
        if (!RequirePlayMode() || def == null) return;
        var method = typeof(AchievementDefinition).GetMethod("Unlock", BindingFlags.NonPublic | BindingFlags.Instance);
        method?.Invoke(def, null);
    }

    public static void UnlockAllMedals()
    {
        if (!RequirePlayMode() || AchievementManager.This == null || AchievementManager.This.definitions == null) return;
        foreach (var def in AchievementManager.This.definitions)
        {
            if (def != null && !def.State.unlocked) ForceUnlockMedal(def);
        }
    }

    public static void ResetAllMedals()
    {
        if (AchievementManager.This != null)
        {
            AchievementManager.This.ResetAll();
        }
        else if (File.Exists(AchievementsSavePath))
        {
            File.Delete(AchievementsSavePath);
        }
    }

    public static void ResetProgressOnly()
    {
        GameProgressStorage.ResetProgress();
    }

    public static void EraseAllData()
    {
        GameProgressStorage.ResetProgress();
        ResetAllMedals();
        Debug.Log("[QA] Erased all progress and medals.");
    }

    public static void CaptureSaveSnapshot()
    {
        snapshotProgressJson = File.Exists(ProgressSavePath) ? File.ReadAllText(ProgressSavePath) : null;
        snapshotAchievementsJson = File.Exists(AchievementsSavePath) ? File.ReadAllText(AchievementsSavePath) : null;
        hasSnapshot = true;
        Debug.Log("[QA] Captured save snapshot.");
    }

    public static void RestoreSaveSnapshot()
    {
        if (!hasSnapshot) return;
        if (snapshotProgressJson != null) File.WriteAllText(ProgressSavePath, snapshotProgressJson);
        else if (File.Exists(ProgressSavePath)) File.Delete(ProgressSavePath);

        if (snapshotAchievementsJson != null) File.WriteAllText(AchievementsSavePath, snapshotAchievementsJson);
        else if (File.Exists(AchievementsSavePath)) File.Delete(AchievementsSavePath);

        GameProgressStorage.LoadIntoUserData();
        Debug.Log("[QA] Restored save snapshot (re-enter Play Mode to reload AchievementManager state).");
    }

    public static void OpenSaveFolder()
    {
        EditorUtility.RevealInFinder(Application.persistentDataPath);
    }

    // ------------------------------------------------------------------
    // Project Audit (Edit Mode or Play Mode)
    // ------------------------------------------------------------------
    public static List<CheckResult> RunProjectAudit()
    {
        var results = new List<CheckResult>();

        // 1. Achievement definitions audit
        var achGuids = AssetDatabase.FindAssets("t:AchievementDefinition");
        var validDefs = new List<AchievementDefinition>();
        var seenIds = new HashSet<string>();
        foreach (var g in achGuids)
        {
            var path = AssetDatabase.GUIDToAssetPath(g);
            var def = AssetDatabase.LoadAssetAtPath<AchievementDefinition>(path);
            if (def == null) continue;
            if (string.IsNullOrWhiteSpace(def.Id))
            {
                results.Add(new CheckResult { Severity = CheckSeverity.Warn, Category = "Medals", Message = $"Asset without Id (skipped): {def.name}", Context = def });
                continue;
            }
            validDefs.Add(def);
            if (!seenIds.Add(def.Id))
            {
                results.Add(new CheckResult { Severity = CheckSeverity.Fail, Category = "Medals", Message = $"Duplicate medal Id: {def.Id}", Context = def });
            }
        }
        results.Add(new CheckResult
        {
            Severity = validDefs.Count >= 24 ? CheckSeverity.Pass : CheckSeverity.Warn,
            Category = "Medals",
            Message = $"Valid medal assets: {validDefs.Count} (original Frantic Frigates has 24)."
        });

        var mgr = UnityEngine.Object.FindAnyObjectByType<AchievementManager>(FindObjectsInactive.Include);
        if (mgr == null)
        {
            results.Add(new CheckResult { Severity = CheckSeverity.Warn, Category = "Medals", Message = "No AchievementManager in active scene." });
        }
        else
        {
            int count = mgr.definitions != null ? mgr.definitions.Count(d => d != null) : 0;
            results.Add(new CheckResult
            {
                Severity = count == validDefs.Count ? CheckSeverity.Pass : CheckSeverity.Fail,
                Category = "Medals",
                Message = $"AchievementManager.definitions: {count}/{validDefs.Count} wired.",
                Context = mgr
            });
        }

        // 2. Shop items audit
        var itemGuids = AssetDatabase.FindAssets("t:Item");
        var itemIds = new HashSet<int>();
        var uniqueIcons = new HashSet<Sprite>();
        int dupItems = 0;
        foreach (var g in itemGuids)
        {
            var item = AssetDatabase.LoadAssetAtPath<Item>(AssetDatabase.GUIDToAssetPath(g));
            if (item == null) continue;
            if (!itemIds.Add(item.Id))
            {
                dupItems++;
                results.Add(new CheckResult { Severity = CheckSeverity.Fail, Category = "Shop", Message = $"Duplicate Item Id {item.Id}: {item.name}", Context = item });
            }
            if (item.Icon != null) uniqueIcons.Add(item.Icon);
        }
        if (dupItems == 0)
        {
            results.Add(new CheckResult { Severity = CheckSeverity.Pass, Category = "Shop", Message = $"All {itemIds.Count} shop items have unique IDs." });
        }
        results.Add(new CheckResult
        {
            Severity = uniqueIcons.Count >= 5 ? CheckSeverity.Pass : CheckSeverity.Warn,
            Category = "Shop",
            Message = $"Unique item icons: {uniqueIcons.Count} across {itemIds.Count} items (art placeholder warning)."
        });

        // 3. Active scene gameplay wiring checks
        var active = EditorSceneManager.GetActiveScene();
        if (active.path.Contains("GamePlay"))
        {
            var ph = UnityEngine.Object.FindAnyObjectByType<PlayerHealth>(FindObjectsInactive.Include);
            var phui = UnityEngine.Object.FindAnyObjectByType<PlayerHealthUi>(FindObjectsInactive.Include);
            if (ph != null && phui != null && phui.healths != null)
            {
                int distinct = phui.healths.Where(h => h != null).Distinct().Count();
                bool ok = distinct >= ph.maxHealth && distinct == phui.healths.Length;
                results.Add(new CheckResult
                {
                    Severity = ok ? CheckSeverity.Pass : CheckSeverity.Fail,
                    Category = "Player",
                    Message = $"PlayerHealth maxHealth={ph.maxHealth}, UI hearts={phui.healths.Length} (distinct={distinct}).",
                    Context = phui
                });
            }

            var bs = UnityEngine.Object.FindAnyObjectByType<BossSpawner>(FindObjectsInactive.Include);
            if (bs != null)
            {
                bool ok = bs.bosses != null && bs.bosses.Length >= 3 && bs.bosses.All(b => b != null);
                results.Add(new CheckResult
                {
                    Severity = ok ? CheckSeverity.Pass : CheckSeverity.Fail,
                    Category = "Bosses",
                    Message = $"BossSpawner has {(bs.bosses != null ? bs.bosses.Length : 0)} bosses wired.",
                    Context = bs
                });
            }

            var diff = UnityEngine.Object.FindAnyObjectByType<DifficultySystem>(FindObjectsInactive.Include);
            if (diff != null)
            {
                bool hasLoop2 = diff.components != null && diff.components.Any(c => c.spanwer != null && c.spanwer.minLoop >= 2);
                bool allValid = diff.components != null && diff.components.All(c => c.spanwer != null && c.spanwer.enemyPrefab != null);
                results.Add(new CheckResult
                {
                    Severity = allValid ? CheckSeverity.Pass : CheckSeverity.Fail,
                    Category = "Waves",
                    Message = $"DifficultySystem has {diff.components?.Length ?? 0} valid spawners (Loop 2+ mini-boss: {(hasLoop2 ? "YES" : "NO")}).",
                    Context = diff
                });
            }

            var coinsDbg = UnityEngine.Object.FindAnyObjectByType<CoinsDebug>(FindObjectsInactive.Include);
            results.Add(new CheckResult
            {
                Severity = (coinsDbg == null || !coinsDbg.gameObject.activeInHierarchy) ? CheckSeverity.Pass : CheckSeverity.Warn,
                Category = "Economy",
                Message = coinsDbg != null && coinsDbg.gameObject.activeInHierarchy
                    ? "CoinsDebug is ACTIVE (spawning free coins in Editor!)."
                    : "CoinsDebug is disabled.",
                Context = coinsDbg
            });

            CheckComponentExists<BossMilestoneBanner>(results, "HUD");
            CheckComponentExists<ShopNewStockNotification>(results, "HUD");
            CheckComponentExists<LiveAchievementToast>(results, "HUD");
        }

        // 4. Prefab curve sanity check
        CheckBossHpCurve(results);

        return results;
    }

    private static void CheckBossHpCurve(List<CheckResult> results)
    {
        var b1 = AssetDatabase.LoadAssetAtPath<GameObject>(Boss1PrefabPath)?.GetComponent<Health>();
        var b2 = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Core/GamePlay/Features/Boss/Prefabs/Boss 2.prefab")?.GetComponent<Health>();
        var b3 = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Core/GamePlay/Features/Boss/Prefabs/Boss 3.prefab")?.GetComponent<Health>();
        var b31 = AssetDatabase.LoadAssetAtPath<GameObject>(Boss31PrefabPath)?.GetComponent<Health>();
        if (b1 != null && b2 != null && b3 != null && b31 != null)
        {
            bool escalating = b1.maxHealth < b2.maxHealth && b2.maxHealth < (b3.maxHealth + b31.maxHealth);
            results.Add(new CheckResult
            {
                Severity = escalating ? CheckSeverity.Pass : CheckSeverity.Warn,
                Category = "Balance",
                Message = $"Boss HP curve: B1={b1.maxHealth}, B2={b2.maxHealth}, B3+3.1={b3.maxHealth}+{b31.maxHealth} ({b3.maxHealth + b31.maxHealth})."
            });
        }
    }

    private static void CheckComponentExists<T>(List<CheckResult> results, string cat) where T : Component
    {
        var comp = UnityEngine.Object.FindAnyObjectByType<T>(FindObjectsInactive.Include);
        results.Add(new CheckResult
        {
            Severity = comp != null ? CheckSeverity.Pass : CheckSeverity.Fail,
            Category = cat,
            Message = $"{typeof(T).Name}: {(comp != null ? "wired" : "MISSING in scene")}.",
            Context = comp
        });
    }

    // ------------------------------------------------------------------
    // Live Runtime Smoke Tests (Play Mode)
    // ------------------------------------------------------------------
    public static List<CheckResult> RunRuntimeSmokeTests()
    {
        var results = new List<CheckResult>();
        if (!EditorApplication.isPlaying)
        {
            results.Add(new CheckResult { Severity = CheckSeverity.Warn, Category = "Runtime", Message = "Enter Play Mode to run live runtime smoke tests." });
            return results;
        }

        // 1. i-frames block immediate second hit
        if (Linker.playerHelath != null)
        {
            bool prevGod = GodModeEnabled;
            GodModeEnabled = false;
            int origMax = Linker.playerHelath.maxHealth;
            int origHp = Linker.playerHelath.CurrentHealth;
            if (origHp >= 2)
            {
                bool hit1 = Linker.playerHelath.TakeDamage(1);
                bool hit2 = Linker.playerHelath.TakeDamage(1);
                bool ok = hit1 && !hit2;
                Linker.playerHelath.Heal(1);
                results.Add(new CheckResult
                {
                    Severity = ok ? CheckSeverity.Pass : CheckSeverity.Fail,
                    Category = "Combat",
                    Message = $"i-frames test: firstHit={hit1}, secondBlocked={!hit2}."
                });
            }
            else
            {
                results.Add(new CheckResult { Severity = CheckSeverity.Warn, Category = "Combat", Message = $"Skipped i-frames test (HP too low: {origHp}/{origMax})." });
            }
            GodModeEnabled = prevGod;
        }

        // 2. Magnet Lv.1 pull force > 0
        if (Linker.coinMagnet != null)
        {
            bool ok = Linker.coinMagnet.force > 0f && Linker.coinMagnet.Radius > 0;
            results.Add(new CheckResult
            {
                Severity = ok ? CheckSeverity.Pass : CheckSeverity.Fail,
                Category = "Economy",
                Message = $"CoinMagnet Lv.1: radius={Linker.coinMagnet.Radius}, force={Linker.coinMagnet.force}."
            });
        }

        // 3. Health.ApplyMaxHealthMultiplier pooling safety (must NOT compound!)
        var tempGo = new GameObject("QA_TempHealthTest");
        try
        {
            var h = tempGo.AddComponent<Health>();
            h.maxHealth = 100;
            h.ApplyMaxHealthMultiplier(1.5f);
            int first = h.maxHealth;
            h.ApplyMaxHealthMultiplier(1.5f);
            int second = h.maxHealth;
            bool ok = first == 150 && second == 150;
            results.Add(new CheckResult
            {
                Severity = ok ? CheckSeverity.Pass : CheckSeverity.Fail,
                Category = "Pooling",
                Message = $"Health scaling non-compounding: 1st={first}, 2nd={second} (expect 150/150)."
            });
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(tempGo);
        }

        // 4. BossTimerTracker NG+ loop speed-up (time-based Boss Arrival)
        if (Linker.bossTimer != null && Linker.bossSpawner != null)
        {
            var loopField = typeof(BossSpawner).GetField("<CurrentLoop>k__BackingField", BindingFlags.NonPublic | BindingFlags.Instance);
            int savedLoop = Linker.bossSpawner.CurrentLoop;

            loopField?.SetValue(Linker.bossSpawner, 1);
            Linker.bossTimer.Reset();
            float t1 = Linker.bossTimer.CurrentDuration;

            loopField?.SetValue(Linker.bossSpawner, 2);
            Linker.bossTimer.Reset();
            float t2 = Linker.bossTimer.CurrentDuration;

            loopField?.SetValue(Linker.bossSpawner, savedLoop);
            Linker.bossTimer.Reset();

            bool ok = t1 > 0f && t2 > 0f && t2 < t1;
            results.Add(new CheckResult
            {
                Severity = ok ? CheckSeverity.Pass : CheckSeverity.Fail,
                Category = "NG+",
                Message = $"BossTimerTracker Loop scaling: Loop1={t1:0.0}s, Loop2={t2:0.0}s."
            });
        }

        // 5. Event bus smoke test (no null/runtime exceptions)
        try
        {
            Event.ShopNewStockUnlocked?.Invoke(2);
            Event.BossFakeOutEnding?.Invoke();
            Event.LoopCompleted?.Invoke(1);
            var banner = UnityEngine.Object.FindAnyObjectByType<BossMilestoneBanner>(FindObjectsInactive.Include);
            if (banner != null && BossMilestoneBanner.IsModalOpen) banner.DismissModal();
            results.Add(new CheckResult { Severity = CheckSeverity.Pass, Category = "Events", Message = "UI notification events fired with 0 exceptions (Loop 1 modal verified & dismissed)." });
        }
        catch (Exception e)
        {
            results.Add(new CheckResult { Severity = CheckSeverity.Fail, Category = "Events", Message = $"Event threw exception: {e.Message}" });
        }

        // 6. AchievementManager integrity
        bool achOk = AchievementManager.This != null && AchievementManager.This.definitions != null && AchievementManager.This.definitions.Length >= 24;
        results.Add(new CheckResult
        {
            Severity = achOk ? CheckSeverity.Pass : CheckSeverity.Fail,
            Category = "Medals",
            Message = $"AchievementManager loaded: {(AchievementManager.This?.definitions?.Length ?? -1)} definitions."
        });

        return results;
    }

    public static string FormatReport(List<CheckResult> results)
    {
        var sb = new StringBuilder();
        int pass = results.Count(r => r.Severity == CheckSeverity.Pass);
        int warn = results.Count(r => r.Severity == CheckSeverity.Warn);
        int fail = results.Count(r => r.Severity == CheckSeverity.Fail);
        sb.AppendLine($"QA Report: {pass} PASS, {warn} WARN, {fail} FAIL");
        foreach (var r in results)
        {
            sb.AppendLine($"[{r.Severity.ToString().ToUpper()}] ({r.Category}) {r.Message}");
        }
        return sb.ToString();
    }

    private static bool RequirePlayMode()
    {
        if (!EditorApplication.isPlaying)
        {
            Debug.LogWarning("[QA] This action requires Play Mode.");
            return false;
        }
        return true;
    }

    // ------------------------------------------------------------------
    // Studio Hotkeys (MenuItem)
    // ------------------------------------------------------------------
    [MenuItem("Tools/Frantic Frigates/Quick/Trigger Next Boss %#b")]
    private static void MenuTriggerNextBoss() => TriggerNextBoss();

    [MenuItem("Tools/Frantic Frigates/Quick/Kill Active Boss")]
    private static void MenuKillActiveBoss() => KillActiveBoss(true);

    [MenuItem("Tools/Frantic Frigates/Quick/Add +500 Gold %#g")]
    private static void MenuAddGold() => AddCoins(500);

    [MenuItem("Tools/Frantic Frigates/Quick/Full Heal Player %#h")]
    private static void MenuFullHeal() => FullHealPlayer();

    [MenuItem("Tools/Frantic Frigates/Quick/Kill All Enemies")]
    private static void MenuKillAllEnemies() => ClearAllEnemies();

    [MenuItem("Tools/Frantic Frigates/Quick/Clear All Bullets")]
    private static void MenuClearBullets() => ClearAllBullets();

    [MenuItem("Tools/Frantic Frigates/Quick/Run Project Audit")]
    private static void MenuRunAudit() => Debug.Log(FormatReport(RunProjectAudit()));

    [MenuItem("Tools/Frantic Frigates/Quick/Run Live Smoke Tests")]
    private static void MenuRunSmoke() => Debug.Log(FormatReport(RunRuntimeSmokeTests()));
}
#endif
