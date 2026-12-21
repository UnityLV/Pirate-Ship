using System;
using System.IO;
using UnityEngine;

/// <summary>
/// Persists lifetime player progress atomically to Application.persistentDataPath/progress.json,
/// mirroring the atomic write pattern used by AchievementManager.
/// </summary>
public static class GameProgressStorage
{
    private const string FileName = "progress.json";
    private static string SavePath => Path.Combine(Application.persistentDataPath, FileName);
    private static bool loaded;

    [Serializable]
    public class ProgressData
    {
        public int highScore;
        public int coinsAllTime;
        public int runsCompleted;
        public int bestLoop;
        public int bossesDefeatedTotal;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void ResetAndLoadOnBoot()
    {
        loaded = false;
        LoadIntoUserData();
    }

    public static void EnsureLoaded()
    {
        if (!loaded)
        {
            LoadIntoUserData();
        }
    }

    public static void LoadIntoUserData()
    {
        loaded = true;
        try
        {
            if (!File.Exists(SavePath))
            {
                return;
            }

            string json = File.ReadAllText(SavePath);
            if (string.IsNullOrWhiteSpace(json))
            {
                return;
            }

            ProgressData data = JsonUtility.FromJson<ProgressData>(json);
            if (data == null)
            {
                return;
            }

            UserData.hightScore = Mathf.Max(0, data.highScore);
            UserData.coinsAllTime = Mathf.Max(0, data.coinsAllTime);
            UserData.runsCompleted = Mathf.Max(0, data.runsCompleted);
            UserData.bestLoop = Mathf.Max(0, data.bestLoop);
            UserData.bossesDefeatedTotal = Mathf.Max(0, data.bossesDefeatedTotal);
        }
        catch (Exception e)
        {
            Debug.LogWarning($"GameProgressStorage Load failed: {e}");
        }
    }

    public static void SaveFromUserData()
    {
        try
        {
            string dir = Path.GetDirectoryName(SavePath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            ProgressData data = new ProgressData
            {
                highScore = Mathf.Max(0, UserData.hightScore),
                coinsAllTime = Mathf.Max(0, UserData.coinsAllTime),
                runsCompleted = Mathf.Max(0, UserData.runsCompleted),
                bestLoop = Mathf.Max(0, UserData.bestLoop),
                bossesDefeatedTotal = Mathf.Max(0, UserData.bossesDefeatedTotal)
            };

            string json = JsonUtility.ToJson(data, false);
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
            Debug.LogWarning($"GameProgressStorage Save failed: {e}");
        }
    }

    public static void ResetProgress()
    {
        UserData.hightScore = 0;
        UserData.coinsAllTime = 0;
        UserData.runsCompleted = 0;
        UserData.bestLoop = 0;
        UserData.bossesDefeatedTotal = 0;
        loaded = true;

        try
        {
            if (File.Exists(SavePath))
            {
                File.Delete(SavePath);
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning($"GameProgressStorage Reset failed: {e}");
        }
    }
}
