using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#pragma warning disable CS8601
public class ItemBuyUi : MonoBehaviour
{
    public Button button;
    public TMP_Text aboutItemText;
    public static Action<int> ItemBuyAsk;

    private void Awake()
    {
        ItemUi.OnClick += OnItemClicked;
        ItemBuySystem.ItemBought += DisableOffer;
    }

    private void OnDestroy()
    {
        ItemUi.OnClick -= OnItemClicked;
        ItemBuySystem.ItemBought -= DisableOffer;
    }

    private void OnItemClicked(int id, ItemUi itemUi)
    {
        if (ShopHandles.UserHaveThisItem(id) == false)
        {
            EnableOffer(id);
        }
        else
        {
            DisableOffer();
        }
    }

    private void EnableOffer(int itemId)
    {
        button.gameObject.SetActive(true);
        aboutItemText.text = $"Buy item {itemId} for " + ShopHandles.CalculatePrice(itemId) + "$";

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => { ItemBuyAsk?.Invoke(itemId); });
    }

    private void DisableOffer(int _ = 0)
    {
        button.gameObject.SetActive(false);
        aboutItemText.text = "";
    }
}