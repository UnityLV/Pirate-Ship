using System;
using System.Collections.Generic;
using UnityEngine;

public class InventoryUi : MonoBehaviour
{
    public StatsUI statsUI;

    private void Start()
    {
        ShowInventory();
    }

    public void ShowInventory()
    {
        DrawStats(statsUI);
    }

    private void DrawStats(StatsUI statsUI)
    {
        Dictionary<StatType, int> stats = new();
        
        int baseStatValue = 1;
        foreach (StatType stat in Enum.GetValues(typeof(StatType)))
        {
            stats[stat] = baseStatValue;
        }

        foreach (var itemId in userData.Equipped)
        {
            ItemsCollection.Item item = itemsInventory.GetItemById(itemId);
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
            statsUI.SetStatLevel(key, value);
        }
    }
}