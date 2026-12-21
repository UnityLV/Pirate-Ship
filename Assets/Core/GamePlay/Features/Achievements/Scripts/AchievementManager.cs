using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>
/// persistent singleton that loads/saves achievement state as json and initializes all definitions
/// </summary>
[DefaultExecutionOrder(-1001)]
public class AchievementManager : MonoBehaviour
{
    public AchievementDefinition[] definitions;
    
    private readonly Dictionary<string, AchievementState> state = new();
    private IPlatformAchievements platform;
    public static AchievementManager This;
    private string SavePath => Path.Combine(Application.persistentDataPath, "achievements.json");

#if UNITY_EDITOR
    // auto-collects every AchievementDefinition asset with a non-empty Id
    private void OnValidate()
    {


        string filter = $"t:{nameof(AchievementDefinition)}";
        string[] fileGuids = UnityEditor.AssetDatabase.FindAssets(filter);
        List<AchievementDefinition> list = new(fileGuids.Length);
        foreach (var guid in fileGuids)
        {
            string filePath = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
            AchievementDefinition asset = UnityEditor.AssetDatabase.LoadAssetAtPath<AchievementDefinition>(filePath);
            if (asset != null && !string.IsNullOrWhiteSpace(asset.Id))
            {
                list.Add(asset);
            }
        }

        definitions = list.ToArray();
    }
#endif

    private void Awake()
    {
        if (This != null && This != this)
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
            return;
        }
        DontDestroyOnLoad(gameObject);
        This = this;
        platform = CreatePlatform(PlatformKind.Self);
        platform.Initialize();

        Load();
        
        // Гарантируем состояния и подписки
        if (definitions != null)
        {
            foreach (var def in definitions)
            {
                if (def == null || string.IsNullOrEmpty(def.Id)) continue;
                if (!state.ContainsKey(def.Id))
                    state[def.Id] = new AchievementState();

                def.Init(platform, GetState, Save);
            }
        }
    }
    
    private void OnDestroy()
    {
        if (This != this)
        {
            return;
        }
        
        if (definitions != null)
        {
            foreach (var def in definitions)
                def?.Dispose();
        }

        Save();
    }

    private AchievementState GetState(string id)
    {
        if (!state.TryGetValue(id, out var s))
        {
            s = new AchievementState();
            state[id] = s;
        }

        return s;
    }

    public void ResetAll()
    {
        if (definitions != null)
        {
            foreach (var def in definitions)
            {
                def?.Dispose();
            }
        }

        state.Clear();
        try
        {
            if (File.Exists(SavePath))
            {
                File.Delete(SavePath);
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Achievement Reset failed: {e}");
        }

        if (definitions != null)
        {
            foreach (var def in definitions)
            {
                if (def == null || string.IsNullOrEmpty(def.Id)) continue;
                state[def.Id] = new AchievementState();
                def.Init(platform, GetState, Save);
            }
        }
    }

    #region Save/Load (JsonUtility wrapper)

    [Serializable]
    private class KV
    {
        public string id;
        public bool unlocked;
        public int progress;
    }

    [Serializable]
    private class Wrapper
    {
        public List<KV> items = new();
    }

    // writes via temp file + Replace/Move so a crash mid-write won't corrupt the save
    private void Save()
    {
        try
        {
            var w = new Wrapper();
            foreach (var p in state)
            {
                w.items.Add(new KV { id = p.Key, unlocked = p.Value.unlocked, progress = p.Value.progress });
            }

            var json = JsonUtility.ToJson(w, false);
            string tempPath = SavePath + ".tmp";
            File.WriteAllText(tempPath, json);
            if (File.Exists(SavePath))
            {
                File.Replace(tempPath, SavePath, null);
            }
            else
            {
                File.Move(tempPath, SavePath);
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Achievement Save failed: {e}");
        }
    }

    private void Load()
    {
        try
        {
            if (!File.Exists(SavePath)) return;
            var json = File.ReadAllText(SavePath);
            var w = JsonUtility.FromJson<Wrapper>(json);
            state.Clear();
            if (w?.items != null)
            {
                for (int i = 0; i < w.items.Count; i++)
                {
                    var kv = w.items[i];
                    if (kv == null || string.IsNullOrEmpty(kv.id)) continue;
                    state[kv.id] = new AchievementState { unlocked = kv.unlocked, progress = kv.progress };
                }
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Achievement Load failed: {e}");
        }
    }

    #endregion
    

    #region Platform Factory

    public enum PlatformKind
    {
        Noop,
        Steam,
        GooglePlay,
        Self,
    }

    private IPlatformAchievements CreatePlatform(PlatformKind kind)
    {
        switch (kind)
        {
            case PlatformKind.Steam:
                return new SteamPlatformAchievements();
            case PlatformKind.GooglePlay:
                return new GooglePlayPlatformAchievements();
            case PlatformKind.Self:
                return new SelfPlatformAchievements();
            default:
                return new EmptyPlatformAchievements();
        }
    }

    #endregion
}