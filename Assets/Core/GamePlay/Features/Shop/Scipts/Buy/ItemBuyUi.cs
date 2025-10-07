using System;
using Core.GamePlay.Features.Tools.Scripts;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#pragma warning disable CS8601
public class ItemBuyUi : MonoBehaviour
{
    public Button button;
    public TMP_Text aboutItemText;
   

    private void Awake()
    {
        ItemContainer.OnClick += OnItemClicked;
        GameEventBus.ItemBought += DisableOffer;
    }

    private void OnDestroy()
    {
        ItemContainer.OnClick -= OnItemClicked;
        GameEventBus.ItemBought -= DisableOffer;
    }

    private void OnItemClicked(int id, ItemContainer itemContainer)
    {
        if (Handles.UserHaveThisItem(id) == false)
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
        button.Enable();
        aboutItemText.text = $"Buy item {itemId} for " + Handles.CalculatePrice(itemId) + "$";

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => { GameEventBus.ItemBuyAsk?.Invoke(itemId); });
    }

    private void DisableOffer(int _ = 0)
    {
        button.Disable();
        aboutItemText.text = "";
    }
}