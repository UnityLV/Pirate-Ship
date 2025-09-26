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
        if (EnoughMoney(id))
        {
            BuyItem(id);
        }
        else
        {
            ShowFuckYouPopUp(id);
        }
    }

    private void ShowFuckYouPopUp(int id)
    {
        popUp.Show(new PopUp.PopUpData(
            $"You need move money for {id}",
            "Hmmmm..."
        ));
    }

    private void BuyItem(int id)
    {
        ShopHandles.ConsumeUserMoney(ShopHandles.CalculatePrice(id));
        ShopHandles.EquipItem(id);
        ItemBought?.Invoke(id);
    }

    private bool EnoughMoney(int id)
    {
        return ShopHandles.UserCanByThisItem(id);
    }

    private void OnDestroy()
    {
        ItemBuyUi.ItemBuyAsk -= ItemBuyAsk;
    }
}