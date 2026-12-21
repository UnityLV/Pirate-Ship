using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#pragma warning disable CS8601

/// <summary>
/// creates shop cells once and updates locked/purchased/available state on inventory changes
/// </summary>
public class ShopItemsUi : MonoBehaviour
{
    public ItemVisualizer itemPrefab;

    private void OnEnable()
    {
        ShowItems(itemsInventory, userData);
        Event.ItemBought += OnItemBought;
        Event.ItemSold += OnItemSold;
    }

    private void OnDisable()
    {
        Event.ItemBought -= OnItemBought;
        Event.ItemSold -= OnItemSold;
    }

    private void OnItemSold()
    {
        ShowItems(itemsInventory, userData);
    }

    private void OnItemBought(int id)
    {
        ShowItems(itemsInventory, userData);
    }

    private void ShowItems(Item[] Items, UserData userData)
    {
        if (transform.IsItemsCreated() == false)
        {
            CreateItemUiForEveryInventoryItem(Items, itemPrefab, transform);
        }

        SetDataInItems(Items, userData, transform.Items());
    }

    private void SetDataInItems(Item[] Items, UserData userData, IEnumerable<ItemVisualizer> items)
    {
        foreach ((var data, var ui) in Items.Zip(items, (itemData, itemUI) => (itemData, itemUI)))
        {
            ItemUiState itemState = ChooseItemState(data);
            ui.Visualize(data.Id, itemState);
        }
    }

    private void CreateItemUiForEveryInventoryItem(Item[] Items, ItemVisualizer prefab,
        Transform parent)
    {
        for (var i = 0; i < Items.Length; i++)
        {
            var item = Instantiate(prefab, parent);
            item.GetComponent<ItemInteraction>().dragEnabled = false;
            item.GetComponent<ItemInteraction>().storageIndex = i;
            item.GetComponent<ItemInteraction>().group = StorageTypes.Shop;
        }
    }

    private ItemUiState ChooseItemState(Item item)
    {
        if (ItemUnlocked(item.Id) == false)
        {
            return ItemUiState.Locked;
        }

        if (UserHaveThisItem(item.Id))
        {
            return ItemUiState.Purchased;
        }

        return ItemUiState.Available;
    }
}