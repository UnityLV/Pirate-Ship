using System.Linq;
using UnityEngine;

/// <summary>
/// validates unlock, gold and free inventory slot before purchasing an item
/// </summary>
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
            ShowNotEnoughMoneyPopUp(id);
            return;
        }

        if (HasSlots() == false)
        {
            ShowNoSlotsPopUp();
            return;
        }

        BuyItem(id);
    }

    private void ShowNotEnoughMoneyPopUp(int id) =>
        popUp.Show(new($"Not enough gold for {GetItemDisplayName(id)} ({CalculatePrice(id)}$).", "Not enough gold"));

    private void ShowNoSlotsPopUp() =>
        popUp.Show(new("No free inventory slots.\nSell an item or upgrade your ship first.", "Inventory full"));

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