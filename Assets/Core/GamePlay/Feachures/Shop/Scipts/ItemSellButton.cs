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
    public static Action<int> SellButtonClicked;
    private int currentItemId;
    
    private void Awake()
    {
        ItemUi.OnClick += OnItemClicked;
        button.onClick.AddListener( OnSellButtonClicked);
    }

    private void OnDestroy()
    {
        ItemUi.OnClick -= OnItemClicked;
    }

    private void OnSellButtonClicked()
    {
        if (currentItemId == 0)
        {
            return;
        }
        SellButtonClicked?.Invoke(currentItemId);
    }

    private void OnItemClicked(int id, ItemUi item)
    {
        currentItemId = 0;
        if (PlayerHaveThisItem(id))
        {
            currentItemId = id;
            EnableButton();
        }
        else
        {
            DisableButton();
        }
    }

    private bool PlayerHaveThisItem(int id)
    {
        return userData.Equipped.Contains(id);
    }

    private void DisableButton()
    {
        button.gameObject.SetActive(false);
        aboutItemText.text = "";
    }

    private void EnableButton()
    {
        button.gameObject.SetActive(true);
        aboutItemText.text = "Sell for " +  ItemSellSystem.CalculateSellPrice(currentItemId) + " coins";
    }
}