using System;
using Sirenix.OdinInspector;
using UnityEngine;



[CreateAssetMenu]
public class ShopInventory : ScriptableObject
{
    public ShopInventoryData Data;


    public static implicit operator ShopInventoryData(ShopInventory shopInventory)
    {
        return shopInventory.Data;
    }

    [Button]
    private void SetIdAuto()
    {
        for (int i = 0; i < Data.Items.Length; i++)
        {
            Data.Items[i].Id = i + 1;
        }
    }
}