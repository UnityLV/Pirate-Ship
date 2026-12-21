using Core.GamePlay.Features.Tools.Scripts;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#pragma warning disable CS8601 // Possible null reference assignment.

/// <summary>
/// shows the sell button when clicking an owned item in Purchased storage
/// </summary>
public class ItemSellUi : MonoBehaviour
{
    public Button button;
    public TMP_Text aboutItemText;


    private void Awake()
    {
        DisableOffer();

        Event.OnItemClick += OnItemClicked;
        Event.ItemSold += DisableOffer;
        Event.DragDrop += DisableOffer;
        Event.BeginDrag += DisableOffer;
    }

    private void OnDestroy()
    {
        Event.OnItemClick -= OnItemClicked;
        Event.ItemSold -= DisableOffer;
        Event.DragDrop -= DisableOffer;
        Event.BeginDrag -= DisableOffer;


    }

    private void OnItemClicked(int id, StorageTypes item)
    {
        // Only items in Purchased storage can be sold by ItemSellSystem.Sell.
        if (UserPurchaseThisItem(id))
        {
            EnableOffer(id);
        }
        else
        {
            DisableOffer();
        }
    }

    private void DisableOffer(ItemInteraction _)
    {
        DisableOffer();
    }

    private void DisableOffer()
    {
        button.Disable();
        aboutItemText.text = "";
    }

    private void EnableOffer(int itemId)
    {
        button.Enable();
        aboutItemText.text = "Sell for " + Handles.CalculateSellPrice(itemId) + " coins";

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => { Event.SellOfferAsk?.Invoke(itemId); });
    }
}