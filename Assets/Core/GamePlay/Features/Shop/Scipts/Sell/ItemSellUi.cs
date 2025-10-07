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

        ItemContainer.OnClick += OnItemClicked;
        GameEventBus.ItemSold += DisableOffer;
    }

    private void OnDestroy()
    {
        ItemContainer.OnClick -= OnItemClicked;
        GameEventBus.ItemSold -= DisableOffer;
    }

    private void OnItemClicked(int id, ItemContainer item)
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

    private static bool UserHaveThisItem(int id) => Handles.UserHaveThisItem(id);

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
        button.onClick.AddListener(() =>
        {
            GameEventBus.SellOfferAsk?.Invoke(itemId);
        });
    }
}