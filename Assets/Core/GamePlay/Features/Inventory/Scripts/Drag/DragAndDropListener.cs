using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;


/// <summary>
/// reparents dragged item onto the UI canvas, follows touch/mouse, raycasts drop target and restores it
/// </summary>
public class DragAndDropListener : MonoBehaviour
{
    private ItemInteraction from;
    private Transform dragged;

    private Vector3 originalPosition;
    private Vector3 originalScale;
    private Transform originalParent;
    private RectTransform canvasRect;
    public Canvas canvas;

    private void Awake()
    {
        if (canvas != null)
        {
            canvasRect = canvas.transform as RectTransform;
        }
    }

    private void OnEnable()
    {
        Event.BeginDrag += OnBeginDrag;
    }

    private void OnDisable()
    {
        Event.BeginDrag -= OnBeginDrag;
        CancelActiveDrag();
    }

    private void OnBeginDrag(ItemInteraction itemInteraction)
    {
        if (itemInteraction == null || canvas == null) return;
        CancelActiveDrag();

        from = itemInteraction;
        dragged = itemInteraction.GetGameObjectToDrag.transform;
        originalPosition = dragged.localPosition;
        originalScale = dragged.localScale;
        originalParent = dragged.parent;

        dragged.SetParent(canvas.transform, true);
        dragged.SetAsLastSibling();
        // Scale relative to post-reparent localScale (world-space ship modules rescale drastically under a Canvas).
        dragged.localScale *= 1.3f;

        if (dragged.TryGetComponent(out AddSortingGroupMaxLevelOnDrag _) && dragged.GetComponent<SortingGroup>() == null)
        {
            SortingGroup g = dragged.gameObject.AddComponent<SortingGroup>();
            g.sortingOrder = 32767;
        }
    }

    private void CancelActiveDrag()
    {
        if (dragged == null)
        {
            from = null;
            return;
        }

        RestoreDragged(dragged);
        dragged = null;
        from = null;
    }

    private void RestoreDragged(Transform target)
    {
        if (target == null) return;
        target.SetParent(originalParent, true);
        target.localPosition = originalPosition;
        target.localScale = originalScale;
        if (target.TryGetComponent(out AddSortingGroupMaxLevelOnDrag _))
        {
            SortingGroup g = target.GetComponent<SortingGroup>();
            if (g != null)
            {
                Destroy(g);
            }
        }
    }

    private void Update()
    {
        if (dragged == null) return;

        Vector2 touchPos = GetTouchPosition();
        if (canvasRect == null && canvas != null) canvasRect = canvas.transform as RectTransform;
        if (canvasRect != null)
        {
            Camera uiCam = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, touchPos, uiCam, out Vector2 localPoint))
            {
                dragged.localPosition = localPoint + new Vector2(0, 50f);
            }
        }
        else
        {
            dragged.localPosition = touchPos - new Vector2(Screen.width * 0.5f, Screen.height * 0.5f) + new Vector2(0, 50f);
        }

        if (IsTouchEnded())
        {
            HandleDragEnd();
        }
    }

    private void HandleDragEnd()
    {
        var draggedTransform = dragged;
        var dragFrom = from;
        dragged = null;
        from = null;

        ItemInteraction shipDropTarget = null;
        if (EventSystem.current != null)
        {
            PointerEventData eventData = new PointerEventData(EventSystem.current)
            {
                position = GetTouchPosition()
            };

            List<RaycastResult> results = new List<RaycastResult>();
            EventSystem.current.RaycastAll(eventData, results);

            foreach (var result in results)
            {
                var candidate = result.gameObject.GetComponentInParent<ItemInteraction>();
                if (candidate != null && candidate.gameObject != draggedTransform.gameObject && candidate.GetGameObjectToDrag != draggedTransform.gameObject)
                {
                    shipDropTarget = candidate;
                    break;
                }
            }
        }

        RestoreDragged(draggedTransform);

        if (shipDropTarget != null && dragFrom != null &&
            (dragFrom.storageIndex != shipDropTarget.storageIndex || dragFrom.group != shipDropTarget.group))
        {
            DragEvent data = new DragEvent(dragFrom, shipDropTarget);
            DragAndDropLogic.PerformDrag(data);
        }

        Event.DragDrop?.Invoke();
    }

    private static bool TryGetActiveTouch(out UnityEngine.InputSystem.Controls.TouchControl activeTouch)
    {
        activeTouch = null;
        var touchscreen = Touchscreen.current;
        if (touchscreen == null) return false;

        var touches = touchscreen.touches;
        for (int i = 0; i < touches.Count; i++)
        {
            var phase = touches[i].phase.ReadValue();
            if (phase != UnityEngine.InputSystem.TouchPhase.None)
            {
                activeTouch = touches[i];
                return true;
            }
        }
        return false;
    }

    public static bool IsTouchEnded()
    {
        if (TryGetActiveTouch(out var touch))
        {
            var phase = touch.phase.ReadValue();
            return phase == UnityEngine.InputSystem.TouchPhase.Ended ||
                   phase == UnityEngine.InputSystem.TouchPhase.Canceled;
        }
        if (Mouse.current != null)
        {
            return Mouse.current.leftButton.wasReleasedThisFrame;
        }
        return false;
    }

    private Vector2 GetTouchPosition()
    {
        if (TryGetActiveTouch(out var touch))
        {
            return touch.position.ReadValue();
        }
        if (Mouse.current != null)
        {
            return Mouse.current.position.ReadValue();
        }
        return Vector2.zero;
    }
}