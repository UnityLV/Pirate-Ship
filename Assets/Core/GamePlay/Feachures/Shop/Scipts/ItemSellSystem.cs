using UnityEngine;

#pragma warning disable CS8601
public class ItemSellSystem : MonoBehaviour
{
    private void Awake()
    {
        ItemSellButton.SellButtonClicked += AskForSell;
    }

    private void AskForSell(int itemId)
    {
        //shop pop up for accepting sell
        int sellPrice = CalculateSellPrice(itemId);
        popUp.Shop(new PopUp.PopUpData());
    }

    public static int CalculateSellPrice(int itemId)
    {
        ItemsCollection.Item item = itemsInventory.GetItemById(itemId);
        return (int)(item.Price * 0.75f);
    }
}