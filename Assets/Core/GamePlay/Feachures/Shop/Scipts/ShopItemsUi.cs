using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;

#pragma warning disable CS8601

public class ShopItemsUi : MonoBehaviour
{
    public ItemUi itemPrefab;

    private void OnEnable()
    {
        ShowItems(itemsInventory, userData);
        ItemBuySystem.ItemBought += OnItemBought;
    }

    private void OnDisable()
    {
        ItemBuySystem.ItemBought -= OnItemBought;
    }

    private void OnItemBought(int id)
    {
        ShowItems(itemsInventory, userData);
    }

    private void ShowItems(ItemsCollection itemsCollection, UserData userData)
    {
        if (transform.IsItemsCreated() == false)
        {
            CreateItemUiForEveryInventoryItem(itemsCollection, itemPrefab, transform);
        }

        SetDataInItems(itemsCollection, userData, transform.Items());
    }

    private void SetDataInItems(ItemsCollection itemsCollection, UserData userData, IEnumerable<ItemUi> items)
    {
        foreach ((var data, var ui) in itemsCollection.Items.Zip(items, (itemData, itemUI) => (itemData, itemUI)))
        {
            ui.SetData(data.Id, data.Sprite, ChooseItemState(data, userData));
        }
    }

    private void CreateItemUiForEveryInventoryItem(ItemsCollection itemsCollection, ItemUi prefab,
        Transform parent)
    {
        for (var i = 0; i < itemsCollection.Items.Length; i++)
        {
            Instantiate(prefab, parent);
        }
    }

    private ItemUiState ChooseItemState(ItemsCollection.Item item, UserData userData)
    {
        if (userData.ProgressionLevel < item.UnlockLevel)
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