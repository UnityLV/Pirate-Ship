using UnityEngine;

/// <summary>
/// sells an item from Purchased storage immediately (confirm popup below is bypassed)
/// </summary>
#pragma warning disable CS8601
public class ItemSellSystem : MonoBehaviour
{
 

    private void Awake()
    {
        Event.SellOfferAsk += AskForSell;
    }

    private void OnDestroy()
    {
        Event.SellOfferAsk -= AskForSell;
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
            Event.ItemSold?.Invoke();
        }
    }
}