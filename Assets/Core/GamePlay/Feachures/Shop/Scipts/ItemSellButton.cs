using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#pragma warning disable CS8601 // Possible null reference assignment.

public class ItemSellButton : MonoBehaviour
{
    public Button button;
    public TMP_Text aboutItemText;
    public static Action<int> SellOfferAsk;

    private void Awake()
    {
        DisableOffer();

        ItemUi.OnClick += OnItemClicked;
        ItemSellSystem.ItemSold += DisableOffer;
    }

    private void OnDestroy()
    {
        ItemUi.OnClick -= OnItemClicked;
        ItemSellSystem.ItemSold -= DisableOffer;
    }

    private void OnItemClicked(int id, ItemUi item)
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

    private static bool UserHaveThisItem(int id) => userData.UserHaveThisItem(id);

    private void DisableOffer()
    {
        button.gameObject.SetActive(false);
        aboutItemText.text = "";
    }

    private void EnableOffer(int itemId)
    {
        button.gameObject.SetActive(true);
        aboutItemText.text = "Sell for " + ItemSellSystem.CalculateSellPrice(itemId) + " coins";
        
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() =>
        {
            SellOfferAsk?.Invoke(itemId);
        });
    }
}