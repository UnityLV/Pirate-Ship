using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#pragma warning disable CS8601 // Possible null reference assignment.

[RequireComponent(typeof(Image))]
public class ItemUi : MonoBehaviour, IPointerClickHandler
{
    public Image background;
    public Image image;
    private int Id;

    public static Action<int> OnClick;

    public void SetData(int id, Sprite? sprite, ItemUiState uiState)
    {
        Id = id;
        background.raycastTarget = uiState == ItemUiState.Available;
        image.color = uiState switch
        {
            ItemUiState.Locked => new Color(0, 0, 0, 0.5f),
            ItemUiState.Equipped => new Color(1, 1, 1, 0),
            ItemUiState.Available => Color.white,
            ItemUiState.Unclickable => Color.white,
            _ => Color.magenta
        };
        image.sprite = uiState == ItemUiState.Equipped ? null : sprite;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        OnClick?.Invoke(Id);
    }
}