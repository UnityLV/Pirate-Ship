using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#pragma warning disable CS8601

public class ShopItemsUi : MonoBehaviour
{
    public ItemContainer itemPrefab;

    private void OnEnable()
    {
        ShowItems(itemsInventory, userData);
        GameEventBus.ItemBought += OnItemBought;
    }

    private void OnDisable()
    {
        GameEventBus.ItemBought -= OnItemBought;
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

    private void SetDataInItems(Item[] Items, UserData userData, IEnumerable<ItemContainer> items)
    {
        foreach ((var data, var ui) in Items.Zip(items, (itemData, itemUI) => (itemData, itemUI)))
        {
            ui.SetData(data.Id, data.Prefab, ChooseItemState(data, userData));
        }
    }

    private void CreateItemUiForEveryInventoryItem(Item[] Items, ItemContainer prefab,
        Transform parent)
    {
        for (var i = 0; i < Items.Length; i++)
        {
            Instantiate(prefab, parent);
        }
    }

    private ItemUiState ChooseItemState(Item item, UserData userData)
    {
        if (UserData.BossProgressionLevel < item.UnlockLevel)
        {
            return ItemUiState.Locked;
        }

        if (userData.Equipped.Contains(item.Id))
        {
            return ItemUiState.Equipped;
        }

        return ItemUiState.Available;
    }
}