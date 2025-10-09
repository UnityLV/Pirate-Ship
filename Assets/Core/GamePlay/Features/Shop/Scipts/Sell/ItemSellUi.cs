using System;
using Core.GamePlay.Features.Tools.Scripts;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#pragma warning disable CS8601 // Possible null reference assignment.

public class ItemSellUi : MonoBehaviour
{
    public Button button;
    public TMP_Text aboutItemText;


    private void Awake()
    {
        DisableOffer();

        GameEventBus.OnItemClick += OnItemClicked;
        GameEventBus.ItemSold += DisableOffer;
        GameEventBus.DragDrop += DisableOffer;
        GameEventBus.BeginDrag += DisableOffer;
    }

    private void OnDestroy()
    {
        GameEventBus.OnItemClick -= OnItemClicked;
        GameEventBus.ItemSold -= DisableOffer;
        GameEventBus.DragDrop -= DisableOffer;
        GameEventBus.BeginDrag -= DisableOffer;


    }

    private void OnItemClicked(int id, StorageTypes item)
    {
        // try to show ui of sell offer
        if (UserHaveThisItem(id))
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
        button.onClick.AddListener(() => { GameEventBus.SellOfferAsk?.Invoke(itemId); });
    }
}