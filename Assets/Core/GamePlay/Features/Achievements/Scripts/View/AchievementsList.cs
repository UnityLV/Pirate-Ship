using UnityEngine;


/// <summary>
/// rebuilds achievement card views inside root for the given definitions
/// </summary>
public class AchievementsList : MonoBehaviour
{
    public AchievementView prefab;
    public Transform root;

    private void Start()
    {
        if (AchievementManager.This != null && AchievementManager.This.definitions != null)
        {
            ShowAchievement(AchievementManager.This.definitions);
        }
    }

    public void ShowAchievement(AchievementDefinition[] acheivments)
    {
        foreach (Transform child in root)
        {
            Destroy(child.gameObject);
        }

        if (acheivments == null) return;

        foreach (var achievement in acheivments)
        {
            if (achievement == null) continue;
            AchievementView view = Instantiate(prefab, root);
            view.Set(achievement);
        }
    }

}