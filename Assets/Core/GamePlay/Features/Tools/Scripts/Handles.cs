global using static Handles;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#pragma warning disable CS8601
public static class Handles
{
    public static bool UnequipItem(int itemId)
    {
        Debug.unityLogger.Log("UnequipItem");
        if (UserHaveThisItem(itemId, out int indexOf) == false)
        {
            Debug.LogError("You attempted to unequip an item that you do NOT have");
            return false;
        }

        userData.Equipped[indexOf] = 0;
        GameEventBus.UserDataUpdated?.Invoke();
        return true;
    }

    public static void EquipItem(int itemId)
    {
        if (UserHaveThisItem(itemId, out _))
        {
            Debug.LogError($"You attempted to equip an item you ALREADY have");
            return;
        }

        int indexToInsert = Array.IndexOf(userData.Equipped, 0);

        if (indexToInsert == -1)
        {
            Debug.LogError($"No free space to equip an item");
            return;
        }
        
        userData.Equipped[indexToInsert] = itemId;
        GameEventBus.UserDataUpdated?.Invoke();
    }

    public static void ConsumeUserMoney(int amount)
    {
        userData.coins -= amount;
        if (userData.coins < 0)
        {
            userData.coins = 0;
        }

        if (amount > 0)
        {
            GameEventBus.UserMoneyUpdated?.Invoke();
        }
    }

    public static void AddUserMoney(int amount)
    {
        userData.coins += amount;
        GameEventBus.UserMoneyUpdated?.Invoke();
    }

    public static bool UserHaveThisItem(int itemId, out int index)
    {
        index = Array.IndexOf(userData.Equipped, itemId);
        return index != -1;
    }

    public static bool UserHaveThisItem(int itemId)
    {
        return UserHaveThisItem(itemId, out _);
    }

    public static bool UserCanByThisItem(int id)
    {
        return CalculatePrice(id) < userData.coins;
    }

    public static int CalculatePrice(int itemId)
    {
        Item item = itemsInventory.GetItemById(itemId);
        return (int)(item.Price);
    }

    public static Item.Stat[] GetItemStats(int itemId)
    {
        return itemsInventory.GetItemById(itemId).Stats;
    }

    public static int CalculateSellPrice(int itemId)
    {
        Item item = itemsInventory.GetItemById(itemId);
        return (int)(item.Price * 0.75f);
    }

    public static Dictionary<StatType, int> CalculateStatsLevels()
    {
        Dictionary<StatType, int> stats = new();

        int baseStatValue = 1;
        foreach (StatType stat in Enum.GetValues(typeof(StatType)))
        {
            stats[stat] = baseStatValue;
        }

        foreach (var itemId in userData.Equipped.Where(id => id != 0))
        {
            Item item = itemsInventory.GetItemById(itemId);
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

        return stats;
    }
    
    public static void DisableAllComponents(this MonoBehaviour gameObject)
    {
        foreach (var component in gameObject.GetComponentsInChildren<MonoBehaviour>())
        {
            component.enabled = false;
        }
    }
    
    public static void EnableAllComponents(this MonoBehaviour gameObject)
    {
        foreach (var component in gameObject.GetComponentsInChildren<MonoBehaviour>())
        {
            component.enabled = true;
        }
    }
}