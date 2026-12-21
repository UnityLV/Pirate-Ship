using UnityEngine;

/// <summary>
/// maps UI quality levels 1..3 to Unity QualitySettings and persists them in PlayerPrefs
/// </summary>
public class GraphicsSettings : MonoBehaviour
{
    private const string QualityPrefKey = "Settings.Graphics.Level123";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void ApplySavedQualityOnBoot()
    {
        if (PlayerPrefs.HasKey(QualityPrefKey))
        {
            ApplyLevel(PlayerPrefs.GetInt(QualityPrefKey, 2), save: false);
        }
    }

    public void SetLevel123(int level)
    {
        ApplyLevel(level, save: true);
    }

    private static void ApplyLevel(int level, bool save)
    {
        int clampedLevel = Mathf.Clamp(level, 1, 3);
        int qualityCount = QualitySettings.names != null ? QualitySettings.names.Length : 0;
        if (qualityCount > 0)
        {
            // QualitySettings.asset has: 0=Very Low, 1=Low, 2=Medium, 3=High, 4=Very High, 5=Ultra.
            int qualityIndex = Mathf.Clamp(clampedLevel, 0, qualityCount - 1);
            QualitySettings.SetQualityLevel(qualityIndex, applyExpensiveChanges: true);
        }

        Application.targetFrameRate = 60;

        if (save)
        {
            PlayerPrefs.SetInt(QualityPrefKey, clampedLevel);
            PlayerPrefs.Save();
        }
    }
}