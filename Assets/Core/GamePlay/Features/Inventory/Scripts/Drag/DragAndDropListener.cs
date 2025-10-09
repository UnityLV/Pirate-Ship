using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using ZLinq;





public class DragAndDropListener : MonoBehaviour
{
    private ItemInteraction from;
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

    private void OnBeginDrag(ItemInteraction itemInteraction)
    {
        from = itemInteraction;
        dragged = itemInteraction.GetGameObjectToDrag.transform;
        // Сохраняем оригинальную позицию и родителя
        originalPosition = dragged.transform.localPosition;
        originalParent = dragged.transform.parent;

        // Переносим предмет в корень canvas для свободного перемещения
        dragged.transform.SetParent(canvas.transform, true);
        dragged.transform.SetAsLastSibling(); // Рисуем поверх всего
        dragged.transform.localScale *= 1.3f;

        if (dragged.TryGetComponent(out AddSortingGroupMaxLevelOnDrag _))
        {
            SortingGroup g = dragged.AddComponent<SortingGroup>();
            g.sortingOrder = 32767;
        }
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

        ItemInteraction shipDropTarget = null;
        foreach (var result in results)
        {
            shipDropTarget = result.gameObject.GetComponent<ItemInteraction>();
            if (shipDropTarget != null && shipDropTarget.gameObject != dragged.gameObject)
                break;
        }

        //возвращаем на место
        dragged.transform.SetParent(originalParent, true);
        dragged.transform.localPosition = originalPosition;
        dragged.transform.localScale = Vector3.one;
        if (dragged.TryGetComponent(out AddSortingGroupMaxLevelOnDrag _))
        {
            SortingGroup g = dragged.GetComponent<SortingGroup>();
            if (g != null)
            {
                Destroy(g);
            }
        }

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