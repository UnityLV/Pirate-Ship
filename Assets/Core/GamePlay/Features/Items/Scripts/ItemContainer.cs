using System;
using System.Security.Cryptography;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityHFSM;

#pragma warning disable CS8601 // Possible null reference assignment.

[RequireComponent(typeof(Image))]
public class ItemContainer : MonoBehaviour, IPointerClickHandler
{
    public Transform itemPrent;
    public UnityEvent OnClicked;
    public Image background;
    public int Id;

    public static Action<int, ItemContainer> OnClick;
    
    public void SetData(int id, ItemView prefab, ItemUiState uiState)
    {
        Id = id;
        name = Id.ToString();

        background.raycastTarget = uiState == ItemUiState.Available;

        Color color = uiState switch
        {
            ItemUiState.Locked =>Color.black,
            ItemUiState.Hidden => Color.clear,
            ItemUiState.Equipped => Color.clear,
            ItemUiState.Available => Color.white,
            ItemUiState.Unclickable => Color.white,
            _ => Color.magenta
        };
        RemoveOldItem();
        if (color != Color.clear && prefab != null)
        {
            var instance = Instantiate(prefab, itemPrent);
            instance.SetColor(color);
        }
        
    }

    private void RemoveOldItem()
    {
        if (itemPrent.childCount > 0)
        {
            foreach (Transform child in itemPrent)
            {
                Destroy(child.gameObject);
            }
        }
    }

    [Button]
    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log("Click");
        OnClick?.Invoke(Id, this);
        OnClicked?.Invoke();
    }
}