using Core.GamePlay.Features.Tools.Scripts;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// shows the buy button when clicking an unlocked unowned item and hides it on drag/trade
/// </summary>
#pragma warning disable CS8601
public class ItemBuyUi : MonoBehaviour
{
    public Button button;
    public TMP_Text aboutItemText;


    private void Awake()
    {
        DisableOffer();
        Event.OnItemClick += OnItemClicked;
        Event.ItemBought += DisableOffer;
        Event.ItemSold += OnResetOffer;
        Event.DragDrop += OnResetOffer;
        Event.BeginDrag += OnBeginDrag;
    }

    private void OnDestroy()
    {
        Event.OnItemClick -= OnItemClicked;
        Event.ItemBought -= DisableOffer;
        Event.ItemSold -= OnResetOffer;
        Event.DragDrop -= OnResetOffer;
        Event.BeginDrag -= OnBeginDrag;
    }

    private void OnResetOffer() => DisableOffer();
    private void OnBeginDrag(ItemInteraction _) => DisableOffer();

    private void OnItemClicked(int id, StorageTypes itemContainer)
    {
        if (UserHaveThisItem(id) == false && ItemUnlocked(id))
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
        string bonusText = GetItemBonusText(itemId);
        string header = $"Buy {GetItemDisplayName(itemId)} for {CalculatePrice(itemId)}$";
        aboutItemText.text = string.IsNullOrEmpty(bonusText) ? header : $"{header}\n{bonusText}";

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => { Event.ItemBuyAsk?.Invoke(itemId); });
    }

    private void DisableOffer(int _ = 0)
    {
        button.Disable();
        aboutItemText.text = "";
    }
}