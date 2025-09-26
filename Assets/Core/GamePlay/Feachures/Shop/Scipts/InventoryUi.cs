using System;
using System.Collections.Generic;
using UnityEngine;

public class InventoryUi : MonoBehaviour
{
    public StatsUI statsUI;
    public EquippedItemsUi equippedItemsUi;

    private void Awake()
    {
        userData.Updated += ShowInventory;
    }

    private void OnEnable()
    {
        ShowInventory();
    }

    private void ShowInventory()
    {
        statsUI.DrawStats(userData, itemsInventory);
        equippedItemsUi.ShowItems(userData, itemsInventory);
    }
}