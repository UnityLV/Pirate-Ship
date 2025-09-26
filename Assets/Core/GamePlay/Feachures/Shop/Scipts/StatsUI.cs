using System;
using System.Collections.Generic;
using UnityEngine;

public class StatsUI : MonoBehaviour
{
    public StatRow[] statRows;

    public void DrawStats(UserData userData, ItemsInventory items)
    {
        Dictionary<StatType, int> stats = new();
        
        int baseStatValue = 1;
        foreach (StatType stat in Enum.GetValues(typeof(StatType)))
        {
            stats[stat] = baseStatValue;
        }

        foreach (var itemId in userData.Equipped)
        {
            ItemsCollection.Item item = items.GetItemById(itemId);
            foreach (var stat in item.Stats)
            {
                if (stats.ContainsKey(stat.Type))
                {
                    stats[stat.Type] += stat.Value;
                }
                else
                {
                    stats[stat.Type] = stat.Value;
                }
            }
        }

        foreach ((StatType key, int value) in stats)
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
    public class StatRow
    {
        public StatType statType;
        public StatUi statUi;
    }
}