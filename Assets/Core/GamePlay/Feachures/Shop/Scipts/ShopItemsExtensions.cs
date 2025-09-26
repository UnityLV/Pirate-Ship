using System.Collections.Generic;
using UnityEngine;

#pragma warning disable CS8601
public static class ShopItemsExtensions
{
    public static bool IsItemsCreated(this Transform itemsContainer)
    {
        return itemsContainer.childCount > 0;
    }

    public static IEnumerable<ItemUi> Items(this Transform itemsContainer)
    {
        foreach (Transform child in itemsContainer)
        {
            yield return child.GetComponent<ItemUi>();
        }
    }
}