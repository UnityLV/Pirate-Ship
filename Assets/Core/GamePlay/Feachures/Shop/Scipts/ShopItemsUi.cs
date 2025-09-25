using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;

#pragma warning disable CS8601
public class ShopItemsUi : MonoBehaviour
{
    public ShopItemUI itemPrefab;

    private void OnEnable()
    {
        ShowItems(shopInventory, userData);
    }

    public void ShowItems(ShopInventoryData shopInventoryData, UserData userData)
    {
        if (transform.IsItemsCreated() == false)
        {
            CreateItemUiForEveryInventoryItem(shopInventoryData, itemPrefab, transform);
        }

        SetDataInItems(shopInventoryData, userData, transform.Items());
    }

    private void SetDataInItems(ShopInventoryData shopInventoryData, UserData userData, IEnumerable<ShopItemUI> items)
    {
        foreach ((var data, var ui) in shopInventoryData.Items.Zip(items, (itemData, itemUI) => (itemData, itemUI)))
        {
            ui.SetData(data.Id, data.Sprite, ChooseItemState(data, userData));
        }
    }

    private void CreateItemUiForEveryInventoryItem(ShopInventoryData shopInventoryData, ShopItemUI prefab,
        Transform parent)
    {
        for (var i = 0; i < shopInventoryData.Items.Length; i++)
        {
            Instantiate(prefab, parent);
        }
    }

    private ShopItemState ChooseItemState(ShopInventoryData.ShopInventoryDataItem item, UserData userData)
    {
        if (userData.ProgressionLevel < item.UnlockLevel)
        {
            return ShopItemState.Locked;
        }

        if (userData.Equipped.Contains(item.Id))
        {
            return ShopItemState.Equipped;
        }

        return ShopItemState.Available;
    }
}

public static class ShopItemsExtensions
{
    public static bool IsItemsCreated(this Transform itemsContainer)
    {
        return itemsContainer.childCount > 0;
    }

    public static IEnumerable<ShopItemUI> Items(this Transform itemsContainer)
    {
        foreach (Transform child in itemsContainer)
        {
            yield return child.GetComponent<ShopItemUI>();
        }
    }
}