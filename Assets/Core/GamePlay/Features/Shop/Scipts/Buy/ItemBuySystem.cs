using System.Linq;
using UnityEngine;

#pragma warning disable CS8601
public class ItemBuySystem : MonoBehaviour
{
    private void Awake()
    {
        Event.ItemBuyAsk += ItemBuyAsk;
    }

    private void ItemBuyAsk(int id)
    {
        if (UserHaveThisItem(id))
        {
            return;
        }

        if (ItemUnlocked(id) == false)
        {
            popUp.Show(new($"This item is locked", "Locked"));
            return;
        }

        if (UserCanByThisItem(id) == false)
        {
            ShowFuckYouPopUp(id);
            return;
        }

        if (HasSlots() == false)
        {
            ShowFuckYouPopUp2();
            return;
        }

        BuyItem(id);
    }

    private void ShowFuckYouPopUp(int id) => 
        popUp.Show(new($"You need more money for {id}", "Hmmmm..."));

    private void ShowFuckYouPopUp2() => 
        popUp.Show(new($"You have no slots for this item!!!\nBe better!!!", "Hmmmm..."));

    private void BuyItem(int id)
    {
        int price = CalculatePrice(id);
        if (PurchaseItem(id))
        {
            ConsumeUserMoney(price);
            Event.ItemBought?.Invoke(id);
        }
    }
    

    private bool HasSlots()
    {
        return userData.Purchased.Any(p => p == 0);
    }

    private void OnDestroy()
    {
        Event.ItemBuyAsk -= ItemBuyAsk;
    }
}