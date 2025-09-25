using System;
using UnityEngine;

public class EquippedItemsUi : MonoBehaviour
{
    public ItemUi[] ItemsUi;

    private void Start()
    {
        ShowItems(userData, itemsInventory);
    }

    public void ShowItems(UserData userData, ItemsInventory items)
    {
        for (int i = 0; i < userData.Equipped.Length; i++)
        {
            ItemsCollection.Item equipped = items[userData.Equipped[i]];
            ItemsUi[i].SetData(equipped.Id,equipped.Sprite,ItemUiState.Unclickable);
        }

        for (int i = userData.Equipped.Length; i < ItemsUi.Length; i++)
        {
            ItemsUi[i].SetData(-1, null, ItemUiState.Hidden);
        }
    }
}