using System;
using UnityEngine;

public class EquippedItemsUi : MonoBehaviour
{
    public ItemContainer[] ItemsUi;

    private void OnValidate()
    {
        ItemsUi = GetComponentsInChildren<ItemContainer>();
    }

    public void ShowItems()
    {
        for (int i = 0; i < userData.Equipped.Length; i++)
        {
            int id = userData.Equipped[i];
            if (id == 0)
            {
                ItemsUi[i].SetData(0, ItemUiState.Available);
                continue;
            }

            Item equipped = itemsInventory[id];
            ItemsUi[i].SetData(equipped.Id, ItemUiState.Available);
        }

        for (int i = userData.Equipped.Length; i < ItemsUi.Length; i++)
        {
            ItemsUi[i].SetData(0, ItemUiState.Available);
        }
    }
}