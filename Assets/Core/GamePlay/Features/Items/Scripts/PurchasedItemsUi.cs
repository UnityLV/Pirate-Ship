using NaughtyAttributes;
using UnityEngine;

/// <summary>
/// binds owned inventory slots (userData.Purchased) to their UI cells and drag metadata
/// </summary>
public class PurchasedItemsUi : MonoBehaviour
{
    public ItemVisualizer[] ItemsUi;


    [Button]
    public void ShowItems()
    {
        for (int i = 0; i < userData.Purchased.Length; i++)
        {
            if (ItemsUi[i].TryGetComponent(out ItemInteraction dragTarget))
            {
                dragTarget.storageIndex = i;
                dragTarget.group = StorageTypes.Purchased;
            }

            int id = userData.Purchased[i];
            if (id == 0)
            {
                ItemsUi[i].Visualize(0, ItemUiState.Available);
                continue;
            }

            Item equipped = itemsInventory[id];
            ItemsUi[i].Visualize(equipped.Id, ItemUiState.Available);
        }

        // for (int i = userData.Purchased.Length; i < ItemsUi.Length; i++)
        // {
        //     if (ItemsUi[i].TryGetComponent(out ItemInteraction dragTarget))
        //     {
        //         dragTarget.storageIndex = i;
        //         dragTarget.itemId = userData.Purchased[i];
        //         dragTarget.group = StorageTypes.Purchased;
        //     }
        //
        //     ItemsUi[i].Visualize(0, ItemUiState.Hidden);
        // }
    }
}