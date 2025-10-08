using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class InventoryStatsUI : MonoBehaviour
{
    public InventoryStatRow[] statRows;


    public void DrawStats()
    {
        foreach ((StatType key, int value) in CalculateStatsLevels())
        {
            SetStatLevel(key, value);
        }
    }

    private void SetStatLevel(StatType statType, int value)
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

    //from start to end highlight stat points
    public void HighlightCurrentStats(Item.Stat[] stat)
    {
        Dictionary<StatType, int> stats = stat.ToDictionary(s => s.Type, s => s.Value);
        Dictionary<StatType, int> currentStats = CalculateStatsLevels();

        foreach (var statRow in statRows)
        {
            if (stats.TryGetValue(statRow.statType, out int value))
            {
                statRow.statUi.AddHighlightLevel(currentStats[statRow.statType] - value, currentStats[statRow.statType] - 1);
            }
        }
    }

    public void HighlightAdditionalStats(Item.Stat[] stat)
    {
        Dictionary<StatType, int> extraStats = stat.ToDictionary(s => s.Type, s => s.Value);
        Dictionary<StatType, int> currentStats = CalculateStatsLevels();

        foreach (var statRow in statRows)
        {
            if (extraStats.TryGetValue(statRow.statType, out int value))
            {
                statRow.statUi.AddHighlightLevel(currentStats[statRow.statType], value);
            }
            else
            {
                statRow.statUi.SetLevel(currentStats[statRow.statType]);
            }
        }
    }

    [Serializable]
    public class InventoryStatRow
    {
        public StatType statType;
        public InventoryStatUi statUi;
    }
}