using UnityEngine;

/// <summary>
/// run progress normalized over 3 bosses (killed bosses + progress to next boss)
/// </summary>
public class ProgressCalculator 
{
    public static float CalculateProgressNormalize()
    {
        float maxProgress = 3f;
        float result = 0f;

        if (bossSpawner != null)
        {
            int spawnedCount = bossSpawner.SpawnedBossCount;
            result += Boss.Current != null ? Mathf.Max(0, spawnedCount - 1) : spawnedCount;
        }

        if (bossTimer != null)
        {
            result += bossTimer.ProgressNormalized;
        }

        return Mathf.Clamp01(result / maxProgress);
    }
}
