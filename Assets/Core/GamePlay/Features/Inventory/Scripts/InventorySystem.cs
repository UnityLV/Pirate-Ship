using System;
using Sirenix.OdinInspector;
using UnityEngine;


//display ship with modules   ✓
//display stats of ship from modules    ✓
//display purchased items   ✓
//purchased items can be dragged in to ship modules  ✓
//if item dragged to module that occupied, swap those items ✓
//if item selected equipped highlight stats point in ship stats that this item is giving  ✓
//if item selected purchased highlight stats point in ship stats that this item can give ✓
//if item dragged from ship module and drop on inventory, put this item in inventory, this feature should work with swap system, this is very similar behaviour ✓
//if any purchased item selected show sell button. ✓

public class InventorySystem : MonoBehaviour
{
    public PurchasedItemsUi purchasedItemsUi;
    public InventoryStatsUI statsUI;

    public SlotsUi slotsUi;

    private void OnEnable()
    {
        Draw();
        GameEventBus.UserDataUpdated += Draw;
    }

    private void OnDisable()
    {
        GameEventBus.UserDataUpdated -= Draw;
    }

    [Button]
    public void Draw()
    {
        slotsUi.DrawModules(userData.Equipped);
        statsUI.DrawStats();
        purchasedItemsUi.ShowItems();
    }
}