using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// renders total stat bars and highlights either equipped contribution or candidate gain
/// </summary>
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
        Dictionary<StatType, int> stats = SumStats(stat);
        Dictionary<StatType, int> currentStats = CalculateStatsLevels();

        foreach (var statRow in statRows)
        {
            if (stats.TryGetValue(statRow.statType, out int value))
            {
                statRow.statUi.AddHighlightLevel(currentStats[statRow.statType] - value, value);
            }
        }
    }

    public void HighlightAdditionalStats(Item.Stat[] stat)
    {
        Dictionary<StatType, int> extraStats = SumStats(stat);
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

    private static Dictionary<StatType, int> SumStats(Item.Stat[] stats)
    {
        var result = new Dictionary<StatType, int>();
        if (stats == null) return result;
        for (int i = 0; i < stats.Length; i++)
        {
            var s = stats[i];
            if (result.ContainsKey(s.Type)) result[s.Type] += s.Value;
            else result[s.Type] = s.Value;
        }
        return result;
    }

    [Serializable]
    public class InventoryStatRow
    {
        public StatType statType;
        public InventoryStatUi statUi;
    }
}