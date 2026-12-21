global using static Handles;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// global helpers for equipment/inventory mutations, pricing, stat totals and ship upgrades
/// </summary>
#pragma warning disable CS8601
public static class Handles
{
    public static bool UnEquipItem(int itemId)
    {
        Debug.unityLogger.Log("UnEquipItem");
        if (UserEquipThisItem(itemId, out int indexOf) == false)
        {
            Debug.LogError("You attempted to unequip an item that you do NOT have");
            return false;
        }

        userData.Equipped[indexOf] = 0;
        Event.UserDataUpdated?.Invoke();
        return true;
    }

    public static void EquipItem(int itemId, int atIndex)
    {
        if (UserEquipThisItem(itemId, out _))
        {
            Debug.LogError($"You attempted to equip an item you ALREADY equip");
            return;
        }

        if (userData.Equipped[atIndex] != 0)
        {
            Debug.LogError($"You attempted to equip an item in position where you ALREADY have item");
            atIndex = Array.IndexOf(userData.Equipped, 0);

            if (atIndex == -1)
            {
                Debug.LogError($"No free space to equip an item");
                return;
            }
        }


        userData.Equipped[atIndex] = itemId;
        Event.UserDataUpdated?.Invoke();
    }

    public static bool UnPurchaseItem(int itemId)
    {
        Debug.unityLogger.Log("UnPurchaseItem");
        if (UserPurchaseThisItem(itemId, out int indexOf) == false)
        {
            Debug.LogError("You attempted to UnPurchase an item that you do NOT purchase");
            return false;
        }

        userData.Purchased[indexOf] = 0;
        Event.UserDataUpdated?.Invoke();
        return true;
    }

    public static bool PurchaseItem(int itemId, int atIndex = -1)
    {
        if (UserHaveThisItem(itemId))
        {
            Debug.LogError($"You attempted to purchase an item you ALREADY have");
            return false;
        }

        if (atIndex == -1)
        {
            atIndex = Array.IndexOf(userData.Purchased, 0);
        }

        if (atIndex < 0 || atIndex >= userData.Purchased.Length)
        {
            Debug.LogError($"No free space to purchase item {itemId}");
            return false;
        }

        if (userData.Purchased[atIndex] != 0)
        {
            Debug.LogError($"You attempted to purchase an item in position where you ALREADY have item");
            atIndex = Array.IndexOf(userData.Purchased, 0);
            if (atIndex == -1)
            {
                return false;
            }
        }

        userData.Purchased[atIndex] = itemId;
        Event.UserDataUpdated?.Invoke();
        return true;
    }

    public static void ConsumeUserMoney(int amount)
    {
        if (amount <= 0) return;
        userData.coins = Mathf.Max(0, userData.coins - amount);
        Event.UserMoneyUpdated?.Invoke();
    }

    public static void AddUserMoney(int amount)
    {
        if (amount <= 0) return;
        userData.coins += amount;
        Event.UserMoneyUpdated?.Invoke();
    }

    // Awards spendable cash AND counts toward run score, XP, Starting Gold, and cash medals.
    // Use AddUserMoney for non-earned refunds (e.g., selling items).
    public static void EarnUserMoney(int amount)
    {
        if (amount <= 0) return;
        userData.coins += amount;
        userData.runCoinsEarned += amount;
        Event.UserMoneyUpdated?.Invoke();
    }

    public static int FindItem(StorageTypes storage, int index)
    {
        return storage switch
        {
            StorageTypes.Equipped => userData.Equipped[index],
            StorageTypes.Purchased => userData.Purchased[index],
            StorageTypes.Shop => itemsInventory.Items[index].Id,
            _ => 0,
        };
    }

    public static bool UserHaveThisItem(int itemId)
    {
        return UserEquipThisItem(itemId) || UserPurchaseThisItem(itemId);
    }

    public static bool UserEquipThisItem(int itemId, out int index)
    {
        index = Array.IndexOf(userData.Equipped, itemId);
        return index != -1;
    }

    public static bool UserEquipThisItem(int itemId)
    {
        return UserEquipThisItem(itemId, out _);
    }

    public static bool UserPurchaseThisItem(int itemId, out int index)
    {
        index = Array.IndexOf(userData.Purchased, itemId);
        return index != -1;
    }

    public static bool UserPurchaseThisItem(int itemId)
    {
        return UserPurchaseThisItem(itemId, out _);
    }

    public static bool UserCanByThisItem(int id)
    {
        return CalculatePrice(id) <= userData.coins && ItemUnlocked(id);
    }

    public static bool ItemUnlocked(int itemId)
    {
        Item item = itemsInventory.GetItemById(itemId);

        return Linker.userData.BossProgressionLevel >= item.UnlockLevel;
    }

    public static int CalculatePrice(int itemId)
    {
        Item item = itemsInventory.GetItemById(itemId);
        return (int)(item.Price);
    }

    public static string GetItemDisplayName(int itemId)
    {
        Item item = itemsInventory.GetItemById(itemId);
        if (item == null)
        {
            return $"Item {itemId}";
        }

        if (!string.IsNullOrWhiteSpace(item.DisplayName))
        {
            return item.DisplayName;
        }

        if (item.Stats == null || item.Stats.Length == 0)
        {
            return $"Item {itemId}";
        }

        string statName = FormatStatName(item.Stats[0].Type);
        return $"{statName} Lv.{item.UnlockLevel + 1}";
    }

    public static string GetItemBonusText(int itemId)
    {
        Item item = itemsInventory.GetItemById(itemId);
        if (item == null || item.Stats == null || item.Stats.Length == 0)
        {
            return string.Empty;
        }

        var parts = item.Stats
            .Where(s => s != null && s.Value != 0)
            .Select(s => $"+{s.Value} {FormatStatName(s.Type)}");
        return string.Join("\n", parts);
    }

    public static string FormatStatName(StatType type)
    {
        return type switch
        {
            StatType.Damage => "Weapon",
            StatType.FireRate => "Fire Rate",
            StatType.Speed => "Ship's Speed",
            StatType.Looting => "Loot",
            StatType.Magnet => "Magnet",
            _ => type.ToString()
        };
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

    public const int MaxStatLevel = 8;

    // base value of 1 for every stat before adding equipped item bonuses (clamped to 1..8 like original)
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

        foreach (StatType stat in Enum.GetValues(typeof(StatType)))
        {
            stats[stat] = Mathf.Clamp(stats[stat], 1, MaxStatLevel);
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

    public static int GetShipUpgradeCost()
    {
        return userData.ShipLevel switch
        {
            0 => 0,
            1 => 100,
            2 => 500,
            3 => 1000,
            4 => 2000,
            5 => 999999,
            _ => 0,
        };
    }

    public static bool UserCanByShipUpgrade()
    {
        return userData.ShipLevel >= 1 &&
               userData.ShipLevel < UserData.ShipMaxLevel &&
               GetShipUpgradeCost() <= userData.coins;
    }
}