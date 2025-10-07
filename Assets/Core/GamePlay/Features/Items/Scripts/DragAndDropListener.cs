using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using ZLinq;


public struct DragEvent
{
    public int itemDraggedId;
    public int indexDraggedOn;
    public StorageTypes from;
    public StorageTypes to;

    public DragEvent(int itemDraggedId, int indexDraggedOn, StorageTypes from, StorageTypes to)
    {
        this.itemDraggedId = itemDraggedId;
        this.indexDraggedOn = indexDraggedOn;
        this.from = from;
        this.to = to;
    }

    public override string ToString()
    {
        return $"ItemDraggedId {itemDraggedId}, IndexDraggedOn {indexDraggedOn}";
    }
}


public class DragAndDropListener : MonoBehaviour
{
    private StorageTypes from;
    private int draggedItemId;
    private int fromStorrageIndex;
    private Transform dragged;

    private Vector3 originalPosition;
    private Transform originalParent;
    public Canvas canvas;

    public event Action<DragEvent> DragFinished;

    private void OnEnable()
    {
        DragElement.BeginDrag += OnBeginDrag;
    }

    private void OnDisable()
    {
        DragElement.BeginDrag -= OnBeginDrag;
    }

    private void OnBeginDrag(DragElement dragElement)
    {
        draggedItemId = dragElement.GetDraggedItmId();
        from = dragElement.group;
        dragged = dragElement.GetGameObjectToDrag.transform;
        fromStorrageIndex = dragElement.storageIndex;
        // Сохраняем оригинальную позицию и родителя
        originalPosition = dragged.transform.localPosition;
        originalParent = dragged.transform.parent;

        // Переносим предмет в корень canvas для свободного перемещения
        dragged.transform.SetParent(canvas.transform, true);
        dragged.transform.SetAsLastSibling(); // Рисуем поверх всего
        dragged.transform.localScale *= 1.3f;
    }


    private void Update()
    {
        if (dragged == null) return;

        Vector2 touchPos = GetTouchPosition();
        touchPos -= new Vector2(Screen.width / 2, Screen.height / 2);

        dragged.transform.localPosition = touchPos + new Vector2(0, 50f);
        // Проверяем отпускание
        if (Input.GetMouseButtonUp(0) || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Ended))
        {
            HandleDragEnd();
        }
    }

    private void HandleDragEnd()
    {
        // Raycast для поиска DragDropTarget под курсором
        PointerEventData eventData = new PointerEventData(EventSystem.current)
        {
            position = GetTouchPosition()
        };

        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);

        DragElement shipDropTarget = null;
        foreach (var result in results)
        {
            shipDropTarget = result.gameObject.GetComponent<DragElement>();
            if (shipDropTarget != null && shipDropTarget.gameObject != dragged.gameObject)
                break;
        }

        //возвращаем на место
        dragged.transform.SetParent(originalParent, true);
        dragged.transform.localPosition = originalPosition;
        dragged.transform.localScale = Vector3.one;


        // Пытаемся выполнить drop
        if (shipDropTarget != null && (fromStorrageIndex != shipDropTarget.storageIndex || from != shipDropTarget.group))
        {
            DragEvent data = new DragEvent(draggedItemId, shipDropTarget.storageIndex, from, shipDropTarget.group);

            DragAndDropLogic.PerformDrag(data);
        }


        // Сбрасываем состояние
        dragged = null;
        draggedItemId = 0;
    }

    private Vector2 GetTouchPosition()
    {
        if (Input.touchCount > 0)
            return Input.GetTouch(0).position;
        return Input.mousePosition;
    }
}