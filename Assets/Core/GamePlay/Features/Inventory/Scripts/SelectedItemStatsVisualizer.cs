using UnityEngine;

/// <summary>
/// highlights either current stats (equipped item) or potential gains (purchased/shop item) on click
/// </summary>
public class SelectedItemStatsVisualizer : MonoBehaviour
{
    private int lastContainer = -1;
    private int lastEquipped = -1;


    private void OnEnable()
    {
        Event.OnItemClick += OnItemClicked;
        Event.DragDrop += OnDragDrop;
        Event.ItemSold += OnInventoryChanged;
        Event.ItemBought += OnItemBought;
    }

    private void OnDisable()
    {
        Event.OnItemClick -= OnItemClicked;
        Event.DragDrop -= OnDragDrop;
        Event.ItemSold -= OnInventoryChanged;
        Event.ItemBought -= OnItemBought;
    }

    private void OnDragDrop()
    {
        ClearLastSelected();
        inventoryStatsUi.DrawStats();
    }

    private void OnInventoryChanged()
    {
        ClearLastSelected();
        inventoryStatsUi.DrawStats();
    }

    private void OnItemBought(int _)
    {
        OnInventoryChanged();
    }

    private void OnItemClicked(int id, StorageTypes arg2)
    {
        if (arg2 == StorageTypes.Equipped)
        {
            SelectedEquippedItem(id);
            return;
        }
        if (lastContainer == id)
        {
            lastContainer = -1;
            inventoryStatsUi.DrawStats();
            return;
        }

        ClearLastSelected();
        lastContainer = id;

        ShowAdditionalStatsFromThisItem(id);
    }

    private void SelectedEquippedItem(int itemId)
    {

        if (lastEquipped == itemId)
        {
            lastEquipped = -1;
            inventoryStatsUi.DrawStats();
            return;
        }

        ClearLastSelected();
        lastEquipped = itemId;
        ShowCurrentStats(itemId);
    }


    //highligt stats that this item give
    private void ShowCurrentStats(int itemId)
    {
        var item = itemsInventory[itemId];
        var stats = item.Stats;
        inventoryStatsUi.DrawStats();
        inventoryStatsUi.HighlightCurrentStats(stats);
    }

    private void ShowAdditionalStatsFromThisItem(int itemId)
    {
        var item = itemsInventory[itemId];
        var stats = item.Stats;
        inventoryStatsUi.DrawStats();
        inventoryStatsUi.HighlightAdditionalStats(stats);
    }
    
    private void ClearLastSelected()
    {
        lastContainer = -1;
        lastEquipped = -1;
    }

}