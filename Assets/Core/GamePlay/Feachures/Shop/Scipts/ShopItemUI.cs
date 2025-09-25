using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#pragma warning disable CS8601 // Possible null reference assignment.

[RequireComponent(typeof(Image))]
public class ShopItemUI : MonoBehaviour, IPointerClickHandler
{
    public Image background;
    public Image image;
    private int Id;

    public static Action<int> OnClick;

    public void SetData(int id, Sprite sprite, ShopItemState state)
    {
        Id = id;
        background.raycastTarget = state == ShopItemState.Available;
        image.sprite = state == ShopItemState.Equipped ? null : sprite;
        image.color = state switch
        {
            ShopItemState.Locked => new Color(0, 0, 0, 0.5f),
            ShopItemState.Available => Color.white,
            ShopItemState.Equipped => new Color(1, 1, 1, 0),
            _ => Color.magenta
        };
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        OnClick?.Invoke(Id);
    }
}