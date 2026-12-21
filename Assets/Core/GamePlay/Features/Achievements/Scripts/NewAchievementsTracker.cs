using System.Collections.Generic;
using UnityEngine;


/// <summary>
/// tracks achievements unlocked during the current run (cleared on enable)
/// </summary>
public class NewAchievementsTracker : MonoBehaviour 
{
    public List<AchievementDefinition> newInThisRun;
    [SerializeField] private bool editorMockAchievements;

    private void OnEnable()
    {
        newInThisRun = new List<AchievementDefinition>();
        
#if UNITY_EDITOR
        if (editorMockAchievements && AchievementManager.This != null && AchievementManager.This.definitions != null)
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