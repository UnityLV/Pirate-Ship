using System.Collections.Generic;
using UnityEngine;


public class NewAchievementsTracker : MonoBehaviour 
{
    public List<AchievementDefinition> newInThisRun;

    private void OnEnable()
    {
        newInThisRun = new List<AchievementDefinition>();
        
#if UNITY_EDITOR
        if (AchievementManager.This != null && AchievementManager.This.definitions != null)
        {
            var defs = AchievementManager.This.definitions;
            if (defs.Length > 0 && defs[0] != null) newInThisRun.Add(defs[0]);
            if (defs.Length > 1 && defs[1] != null) newInThisRun.Add(defs[1]);
            if (defs.Length > 3 && defs[3] != null) newInThisRun.Add(defs[3]);
        }
#endif
    }

    public void AddUnlocked(AchievementDefinition achievement)
    {
        if (achievement == null) return;
        newInThisRun ??= new List<AchievementDefinition>();
        if (!newInThisRun.Contains(achievement))
        {
            newInThisRun.Add(achievement);
        }
    }
}