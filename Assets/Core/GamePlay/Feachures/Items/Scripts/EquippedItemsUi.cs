using System;
using UnityEngine;

public class EquippedItemsUi : MonoBehaviour
{
    public ItemUi[] ItemsUi;
    

    public void ShowItems()
    {
        for (int i = 0; i < userData.Equipped.Length; i++)
        {
            ItemsCollection.Item equipped = itemsInventory[userData.Equipped[i]];
            ItemsUi[i].SetData(equipped.Id,equipped.Sprite,ItemUiState.Available);
        }

        for (int i = userData.Equipped.Length; i < ItemsUi.Length; i++)
        {
            ItemsUi[i].SetData(-1, null, ItemUiState.Hidden);
        }
    }
}