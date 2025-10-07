using System;
using UnityEngine;

#pragma warning disable CS8601
public class ItemSellSystem : MonoBehaviour
{
 

    private void Awake()
    {
        GameEventBus.SellOfferAsk += AskForSell;
    }

    private void OnDestroy()
    {
        GameEventBus.SellOfferAsk -= AskForSell;
    }

    private void AskForSell(int itemId)
    {
        Sell(itemId);
        return; //fuck who asked you?
        //shop pop up for accepting sell
        int sellPrice = CalculateSellPrice(itemId);
        popUp.Show(new PopUp.PopUpRequestData(
            $"Are you sure you want to sell this item for {sellPrice}?",
            "Sell item?",
            "Sell",
            "Keep",
            () => Sell(itemId)
        ));
    }

    private void Sell(int id)
    {
        if (UnPurchaseItem(id))
        {
            AddUserMoney(CalculateSellPrice(id));
            GameEventBus.UserDataUpdated?.Invoke();
            GameEventBus.ItemSold?.Invoke();
        }
    }
}