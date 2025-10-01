using System;
using UnityEngine;

#pragma warning disable CS8601
public class ItemSellSystem : MonoBehaviour
{
    public static Action ItemSold;

    private void Awake()
    {
        ItemSellUi.SellOfferAsk += AskForSell;
    }

    private void OnDestroy()
    {
        ItemSellUi.SellOfferAsk -= AskForSell;
    }

    private void AskForSell(int itemId)
    {
        Sell(itemId);
        return; //fuck who asked you?
        //shop pop up for accepting sell
        int sellPrice = Handles.CalculateSellPrice(itemId);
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
        if (Handles.UnequipItem(id))
        {
            Handles.AddUserMoney(Handles.CalculateSellPrice(id));
            userData.Updated?.Invoke();
            ItemSold?.Invoke();
        }
    }
}