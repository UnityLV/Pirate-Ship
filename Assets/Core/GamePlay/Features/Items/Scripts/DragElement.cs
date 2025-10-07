using System;
using UnityEngine;
using UnityEngine.EventSystems;
public enum StorageTypes
{
    Equipped,
    Purchased,
    Shop,
}

public class DragElement : MonoBehaviour, IDragHandler, IBeginDragHandler
{
    public StorageTypes group;
    public int storageIndex;
    public GameObject childrenOf;

    public GameObject GetGameObjectToDrag
    {
        get
        {
      

            if (childrenOf != null)
            {
                if (childrenOf.transform.childCount == 0)
                {
                    return null;
                }
                return childrenOf.transform.GetChild(0).gameObject;
            }

            return null;
        }
    }

    public static Action<DragElement> BeginDrag;

    public void OnDrag(PointerEventData eventData)
    {
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (GetGameObjectToDrag == null)
        {
            return;
        }
        BeginDrag?.Invoke(this);
    }

    public int GetDraggedItmId()
    {
        if (TryGetComponent(out ItemContainer itemContainer))
        {
            return itemContainer.Id;
        }

        if (TryGetComponent(out Slot slot))
        {
            return userData.Equipped[slot.index];
        }

        if (transform.parent.TryGetComponent(out Slot parentSlot))
        {
            return userData.Equipped[parentSlot.index];
        }

        return -1;
    }
}