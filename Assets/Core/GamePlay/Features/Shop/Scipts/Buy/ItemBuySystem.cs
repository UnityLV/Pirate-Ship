using System;
using System.Linq;
using Ami.BroAudio;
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
        popUp.Show(new ($"You need move money for {id}", "Hmmmm..."));

    private void ShowFuckYouPopUp2() => 
        popUp.Show(new ($"You have no slots for this item!!!\nBe better!!!", "Hmmmm..."));

    private void BuyItem(int id)
    {
        ConsumeUserMoney(CalculatePrice(id));
        PurchaseItem(id);
        Event.ItemBought?.Invoke(id);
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