using UnityEngine;

public class SelectedItemStatsVisualizer : MonoBehaviour
{
    private int lastContainer = -1;
    private int lastEquipped = -1;


    private void OnEnable()
    {
        GameEventBus.SelectedEquippedItem += SelectedEquippedItem;
        GameEventBus.OnItemContainerClick += OnItemClicked;
        GameEventBus.DragDrop += ClearLastSelected;
    }

    private void OnDisable()
    {
        GameEventBus.SelectedEquippedItem -= SelectedEquippedItem;
        GameEventBus.OnItemContainerClick -= OnItemClicked;
        GameEventBus.DragDrop -= ClearLastSelected;
    }

    private void OnItemClicked(int id, ItemContainer arg2)
    {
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

    private void SelectedEquippedItem(int index)
    {
        int itemId = userData.Equipped[index];

        if (itemId == 0)
        {
            return;
        }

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