using System;
using Sirenix.OdinInspector;
using UnityEngine;

public class PurchasedItemsUi : MonoBehaviour
{
    public ItemContainer[] ItemsUi;


    [Button]
    public void ShowItems()
    {
        for (int i = 0; i < userData.Purchased.Length; i++)
        {
            if (ItemsUi[i].TryGetComponent(out DragElement dragTarget))
            {
                dragTarget.storageIndex = i;
                dragTarget.group = StorageTypes.Purchased;
            }

            int id = userData.Purchased[i];
            if (id == 0)
            {
                ItemsUi[i].SetData(0, ItemUiState.Available);
                continue;
            }

            Item equipped = itemsInventory[id];
            ItemsUi[i].SetData(equipped.Id, ItemUiState.Available);
        }

        for (int i = userData.Purchased.Length; i < ItemsUi.Length; i++)
        {
            if (ItemsUi[i].TryGetComponent(out DragElement dragTarget))
            {
                dragTarget.storageIndex = i;
                dragTarget.group = StorageTypes.Purchased;
            }

            ItemsUi[i].SetData(0, ItemUiState.Hidden);
        }
    }
}