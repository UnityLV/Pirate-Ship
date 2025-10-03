using System;
using UnityEngine;

public class AchievementsList : MonoBehaviour
{
    public AchievementView prefab;
    public Transform root;

    private void OnEnable()
    {
        ShowAchievement(achievementManager.definitions);
    }

    public void ShowAchievement(AchievementDefinition[] acheivments)
    {
        foreach (Transform child in root)
        {
            Destroy(child.gameObject);
        }

        foreach (var achievement in acheivments)
        {
            AchievementView view = Instantiate(prefab, root);
            view.Set(achievement);
        }
    }

}