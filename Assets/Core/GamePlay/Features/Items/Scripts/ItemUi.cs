using System;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityHFSM;

#pragma warning disable CS8601 // Possible null reference assignment.

[RequireComponent(typeof(Image))]
public class ItemUi : MonoBehaviour, IPointerClickHandler
{
    public UnityEvent OnClicked;
    public Image background;
    public Image image;
    public int Id;

    public static Action<int, ItemUi> OnClick;

    private void OnEnable()
    {
        name = Id.ToString();
    }

    public void SetData(int id, Sprite? sprite, ItemUiState uiState)
    {
        Id = id;
        background.raycastTarget = uiState == ItemUiState.Available;

        image.color = uiState switch
        {
            ItemUiState.Locked => Color.clear + Color.black,
            ItemUiState.Hidden => Color.clear,
            ItemUiState.Equipped => Color.clear,
            ItemUiState.Available => Color.white,
            ItemUiState.Unclickable => Color.white,
            _ => Color.magenta
        };
        image.sprite = uiState == ItemUiState.Equipped ? null : sprite;
        
    }

    [Button]
    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log("Click");
            OnClick?.Invoke(Id, this);
        OnClicked?.Invoke();
    }
}