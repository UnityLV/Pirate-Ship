using System;
using System.Collections.Generic;
using UnityEngine;

public class InventoryUi : MonoBehaviour
{
    public StatsUI statsUI;
    
    
    public void ShowInventory()
    {
        DrawStats(statsUI);
    }

    private void DrawStats(StatsUI statsUI)
    {
        int baseStatValue = 1;
        Dictionary<StatType, int> stats = new();
        
        foreach (var itemId in userData.Equipped)
        {
            if (itemId == 0) continue;
            ItemsCollection.Item item = itemsInventory.GetItemById(itemId);
            foreach (var stat in item.Stats)
            {
                if (stats.ContainsKey(stat.Type))
                {
                    stats[stat.Type] += stat.Value + baseStatValue;
                }
                else
                {
                    stats[stat.Type] = stat.Value;
                }
            }
        }

        foreach ((StatType key, int value) in stats)
        {
            statsUI.SetStatLevel(key, value);
        }
    }
}