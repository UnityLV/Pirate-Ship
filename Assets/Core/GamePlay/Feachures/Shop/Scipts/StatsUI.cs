using System;
using UnityEngine;

public class StatsUI : MonoBehaviour
{
    public StatRow[] statRows;

    public void SetStatLevel(StatType statType, int value)
    {
        foreach (var statRow in statRows)
        {
            if (statRow.statType == statType)
            {
                statRow.statUi.SetLevel(value);
                return;
            }
        }
        
        Debug.LogError($"Stat of type {statType} not found!");
    }
    
    [Serializable]
    public class StatRow
    {
        public StatType statType;
        public StatUi statUi;
    }
}