using UnityEngine;

public class EquippedItemsUi : MonoBehaviour
{
    public ItemContainer[] ItemsUi;


    public void ShowItems()
    {
        for (int i = 0; i < userData.Equipped.Length; i++)
        {
            int id = userData.Equipped[i];
            if (id == 0)
            {
                ItemsUi[i].SetData(0, null, ItemUiState.Hidden);
                continue;
            }

            Item equipped = itemsInventory[id];
            ItemsUi[i].SetData(equipped.Id, equipped.Prefab, ItemUiState.Available);
        }

        for (int i = userData.Equipped.Length; i < ItemsUi.Length; i++)
        {
            ItemsUi[i].SetData(0, null, ItemUiState.Hidden);
        }
    }
}