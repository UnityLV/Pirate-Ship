using UnityEngine;
using UnityEngine.EventSystems;

public enum StorageTypes
{
    Equipped,
    Purchased,
    Shop,
}

/// <summary>
/// pointer/drag adapter on a storage slot; forwards clicks and drags with group + storageIndex
/// </summary>
public class ItemInteraction : MonoBehaviour, IDragHandler, IBeginDragHandler, IPointerClickHandler,IPointerUpHandler
{
    public StorageTypes group;
    public int storageIndex;
    public GameObject childrenOf;
    public GameObject specific;
    public bool dragEnabled = true;
    
    public GameObject GetGameObjectToDrag
    {
        get
        {
            if (specific != null)
            {
                return specific;
            }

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

    public void OnDrag(PointerEventData eventData)
    {
        
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (GetGameObjectToDrag == null)
        {
            return;
        }

        if (dragEnabled == false)
        {
            return;
        }

        Event.BeginDrag?.Invoke(this);
    }
    
    

    public void OnPointerClick(PointerEventData eventData)
    {
        if (FindItem(group, storageIndex) == 0) return;
        Event.OnItemClick?.Invoke(FindItem(group, storageIndex), group);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        Event.OnItemClickUp?.Invoke();
    }
}