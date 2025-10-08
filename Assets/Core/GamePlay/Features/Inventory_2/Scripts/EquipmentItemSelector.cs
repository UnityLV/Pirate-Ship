using System;
using UnityEngine;
using UnityEngine.EventSystems;

//if item selected equipped highlight stats point in ship stats that this item is giving 
public class EquipmentItemSelector : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        if (TryGetComponent(out DragElement element) == false)
        {
            return;
        }

        GameEventBus.SelectedEquippedItem?.Invoke(element.storageIndex);
    }
}