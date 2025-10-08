using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using ZLinq;





public class DragAndDropListener : MonoBehaviour
{
    private DragElement from;
    private Transform dragged;

    private Vector3 originalPosition;
    private Transform originalParent;
    public Canvas canvas;


    private void OnEnable()
    {
        GameEventBus.BeginDrag += OnBeginDrag;
    }

    private void OnDisable()
    {
        GameEventBus.BeginDrag -= OnBeginDrag;
    }

    private void OnBeginDrag(DragElement dragElement)
    {
        from = dragElement;
        dragged = dragElement.GetGameObjectToDrag.transform;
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
        if (shipDropTarget != null && (from.storageIndex != shipDropTarget.storageIndex || from.group != shipDropTarget.group))
        {
            DragEvent data = new DragEvent( from, shipDropTarget);

            DragAndDropLogic.PerformDrag(data);
        }


        // Сбрасываем состояние
        dragged = null;
        from = null;

        GameEventBus.DragDrop?.Invoke();
    }

    private Vector2 GetTouchPosition()
    {
        if (Input.touchCount > 0)
            return Input.GetTouch(0).position;
        return Input.mousePosition;
    }
}