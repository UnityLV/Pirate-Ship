using System;
using System.Security.Cryptography;
using Sirenix.OdinInspector;
using Unity.VisualScripting;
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
    public ItemUiState state;
    
    public void SetData(int id, ItemUiState uiState)
    {
        Id = id;
        name = Id.ToString();
        state = uiState;
        
        background.raycastTarget = true;

        Color color = uiState switch
        {
            ItemUiState.Locked => Color.black,
            ItemUiState.Hidden => Color.clear,
            ItemUiState.Purchased => Color.clear,
            ItemUiState.Available => Color.white,
            ItemUiState.Unclickable => Color.white,
            _ => Color.magenta
        };
        RemoveOldItem();

        if (color != Color.clear && id != 0)
        {
            var prefab = itemsInventory[id].Prefab;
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
        if (Id == 0)
        {
            return;
        }
        Debug.Log("Click");
        GameEventBus.OnItemContainerClick?.Invoke(Id, this);
        OnClicked?.Invoke();
    }
    
}