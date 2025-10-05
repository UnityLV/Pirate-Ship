using System;
using UnityEngine;

public class InventoryUi : MonoBehaviour
{
    public InventoryStatsUI statsUI;
    public EquippedItemsUi equippedItemsUi;

    private void Awake()
    {
        GameEventBus.UserDataUpdated += ShowInventory;
    }

    private void OnDestroy()
    {
        GameEventBus.UserDataUpdated -= ShowInventory;
    }

    private void OnEnable()
    {
        ShowInventory();
    }

    private void ShowInventory()
    {
        statsUI.DrawStats();
        equippedItemsUi.ShowItems();
    }
}