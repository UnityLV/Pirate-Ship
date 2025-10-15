using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using TouchPhase = UnityEngine.TouchPhase;


public class DragAndDropListener : MonoBehaviour
{
    private ItemInteraction from;
    private Transform dragged;

    private Vector3 originalPosition;
    private Transform originalParent;
    public Canvas canvas;


    private void OnEnable()
    {
        Event.BeginDrag += OnBeginDrag;
    }

    private void OnDisable()
    {
        Event.BeginDrag -= OnBeginDrag;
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
        if (IsTouchEnded())
        {
            HandleDragEnd();
        }
    }

    private void HandleDragEnd()
    {
        var dragged = this.dragged;
        this.dragged = null;//dispose state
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
      
        from = null;

        Event.DragDrop?.Invoke();
    }


    public static bool IsTouchEnded()
    {
        // Если есть активный сенсорный экран и хотя бы одно касание
        if (Touchscreen.current != null && Touchscreen.current.touches.Count > 0)
        {
            // Проверяем phase первого касания
            var touch = Touchscreen.current.touches[0];
            // Если касание закончилось (Ended или Canceled), то считается завершённым
            return touch.phase.ReadValue() == UnityEngine.InputSystem.TouchPhase.Ended ||
                   touch.phase.ReadValue() == UnityEngine.InputSystem.TouchPhase.Canceled;
        }
        // Для мыши: считаем "ended", если левая кнопка не нажата (можно использовать leftButton)
        if (Mouse.current != null)
        {
            return Mouse.current.leftButton.wasReleasedThisFrame;
        }
        // Если нет ни мыши, ни тачскрина, считаем touch законченным
        return false;
    }


    private Vector2 GetTouchPosition()
    {
        // Проверяем наличие сенсорного экрана и активных касаний
        if (Touchscreen.current != null && Touchscreen.current.touches.Count > 0)
        {
            return Touchscreen.current.touches[0].position.ReadValue();
        }
        // Используем мышь, если нет касаний
        if (Mouse.current != null)
        {
            return Mouse.current.position.ReadValue();
        }
        // Возвращаем вектор нулевого положения, если ничего не найдено
        return Vector2.zero;
    }
}