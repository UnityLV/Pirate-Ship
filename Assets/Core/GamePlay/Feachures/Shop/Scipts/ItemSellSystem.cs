using System;
using UnityEngine;

#pragma warning disable CS8601
public class ItemSellSystem : MonoBehaviour
{
    public static Action ItemSold;
    private void Awake()
    {
        ItemSellButton.SellOfferAsk += AskForSell;
    }

    private void AskForSell(int itemId)
    {
        //shop pop up for accepting sell
        int sellPrice = CalculateSellPrice(itemId);
        popUp.Shop(new PopUp.PopUpData(
            $"Are you sure you want to sell this item for {sellPrice}?",
            "Sell item?",
            "Sell",
            "Keep",
            () => Sell(itemId)
        ));
    }

    private void Sell(int id)
    {
        int indexOf = Array.IndexOf(userData.Equipped, id);
        if (indexOf != -1)
        {
            //remove element of array and set it
            
            int[] newEquipped = new int[userData.Equipped.Length - 1];
            for (int f = 0,s = 0; f < userData.Equipped.Length; f++)
            {
                if (f == indexOf)
                {
                    continue;
                }

                newEquipped[s++] = userData.Equipped[f];
            }

            userData.Equipped = newEquipped;
            userData.coins += CalculateSellPrice(id);
            userData.Updated?.Invoke();
            ItemSold?.Invoke();
        }
    }

    public static int CalculateSellPrice(int itemId)
    {
        ItemsCollection.Item item = itemsInventory.GetItemById(itemId);
        return (int)(item.Price * 0.75f);
    }
}