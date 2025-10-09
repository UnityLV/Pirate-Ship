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
public class ItemVisualizer : MonoBehaviour
{
    public Image item;
    public Image background;

    public void Visualize(int id, ItemUiState uiState)
    {
        background.raycastTarget = uiState switch
        {
            ItemUiState.Locked => false,
            ItemUiState.Available => true,
            ItemUiState.Purchased => false,
            ItemUiState.UnClickable => false,
            ItemUiState.Hidden => false,
            _ => throw new ArgumentOutOfRangeException(nameof(uiState), uiState, null)
        };

        Color color = uiState switch
        {
            ItemUiState.Locked => Color.black,
            ItemUiState.Hidden => Color.clear,
            ItemUiState.Purchased => Color.clear,
            ItemUiState.Available => Color.white,
            ItemUiState.UnClickable => Color.white,
            _ => Color.magenta
        };
        RemoveOldItem();

        if (color != Color.clear && id != 0)
        {
            item.sprite = itemsInventory[id].Icon;
            item.color = color;
        }

    }

    private void RemoveOldItem()
    {
        item.sprite = null;
        item.color = Color.clear;
    }


}