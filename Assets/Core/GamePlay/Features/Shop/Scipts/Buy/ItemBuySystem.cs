using System;
using UnityEngine;

#pragma warning disable CS8601
public class ItemBuySystem : MonoBehaviour
{
    public static event Action<int> ItemBought;

    private void Awake()
    {
        ItemBuyUi.ItemBuyAsk += ItemBuyAsk;
    }

    private void ItemBuyAsk(int id)
    {
        if (EnoughMoney(id) == false)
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
        EquipItem(id);
        ItemBought?.Invoke(id);
    }

    private bool EnoughMoney(int id)
    {
        return UserCanByThisItem(id);
    }

    private bool HasSlots()
    {
        return UserData.MaxEquippedItems > userData.Equipped.Length;
    }

    private void OnDestroy()
    {
        ItemBuyUi.ItemBuyAsk -= ItemBuyAsk;
    }
}