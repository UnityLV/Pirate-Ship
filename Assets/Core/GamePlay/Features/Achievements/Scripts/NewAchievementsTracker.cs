using System.Collections.Generic;
using UnityEngine;


public class NewAchievementsTracker : MonoBehaviour 
{
    public List<AchievementDefinition> newInThisRun;

    private void OnEnable()
    {
        newInThisRun = new List<AchievementDefinition>();
        newInThisRun.Add(AchievementManager.This.definitions[0]);
        newInThisRun.Add(AchievementManager.This.definitions[1]);
        newInThisRun.Add(AchievementManager.This.definitions[3]);
    }

    public void AddUnlocked(AchievementDefinition achievement)
    {
        newInThisRun.Add(achievement);
    }
}