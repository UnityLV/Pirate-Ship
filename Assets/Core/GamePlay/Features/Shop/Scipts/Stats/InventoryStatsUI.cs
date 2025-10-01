using System;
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

    [Serializable]
    public class InventoryStatRow
    {
        public StatType statType;
        public InventoryStatUi statUi;
    }
}