using System;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;

public class PlayerFocus : MonoBehaviour
{
    public float playerShipWorldUnitsWidth = 2.5f;
    public RectTransform playerBorder;
    private float defaultOrthoSize;
    private Vector3 defaultCameraPosition;

    private Tween sizeTween;
    private Tween positionTween;
    private void Awake()
    {
        defaultOrthoSize = Camera.main.orthographicSize;
    }

    private void OnDisable()
    {
        sizeTween.Kill();
        positionTween.Kill();
    }

    [Button]
    public void Focus(bool on)
    {
        if (Camera.main == null)
        {
            return;
        }
        float zoomTime = 0.4f;
        if (on)
        {
            defaultCameraPosition = Camera.main.transform.position;
            
            // Вычисляем новый размер
            float orthoSize = CalculateOrthoSize();
            // Сразу вычисляем позицию с учётом нового размера
            Vector3 desiredCameraPosition = CalculateCameraPosition(orthoSize);
            
            // Применяем оба изменения одновременно
            sizeTween=  Camera.main.DOOrthoSize(orthoSize, zoomTime);
            positionTween = Camera.main.transform.DOMove(desiredCameraPosition, zoomTime);
        }
        else
        {
            sizeTween = Camera.main.DOOrthoSize(defaultOrthoSize, zoomTime);
            positionTween = Camera.main.transform.DOMove(defaultCameraPosition, zoomTime);
        }
    }

    private float CalculateOrthoSize()
    {
        float currentPixelsPerUnit = Screen.height / (Camera.main.orthographicSize * 2f);
        float playerCurrentScreenSize = playerShipWorldUnitsWidth * currentPixelsPerUnit;
        float desiredScreenSize = playerBorder.rect.width;
        
        float scale = desiredScreenSize / playerCurrentScreenSize;
        return Camera.main.orthographicSize / scale;
    }

    // Принимаем новый orthoSize как параметр вместо использования Camera.main
    private Vector3 CalculateCameraPosition(float newOrthoSize)
    {
        Vector3 current = Camera.main.transform.position;
        
        // Используем переданный размер для вычислений
        Vector3 screenPlayerTarget = GetScreenRect(playerBorder).center;
        Vector3 worldPlayerTarget = ScreenToWorldPointOrtho(screenPlayerTarget, newOrthoSize);
        
        Vector2 diff = (Vector2)player.position - (Vector2)worldPlayerTarget;
        return current + (Vector3)diff;
    }
    
    // Собственная реализация ScreenToWorldPoint с явным orthoSize
    private Vector3 ScreenToWorldPointOrtho(Vector3 screenPoint, float orthoSize)
    {
        Camera cam = Camera.main;
        
        float worldScreenHeight = orthoSize * 2f;
        float worldScreenWidth = worldScreenHeight * cam.aspect;
        
        // Нормализуем координаты относительно центра экрана
        float normalizedX = (screenPoint.x / Screen.width) - 0.5f;
        float normalizedY = (screenPoint.y / Screen.height) - 0.5f;
        
        // Масштабируем на размер видимой области
        Vector3 worldPoint = cam.transform.position;
        worldPoint.x += normalizedX * worldScreenWidth;
        worldPoint.y += normalizedY * worldScreenHeight;
        worldPoint.z += screenPoint.z;
        
        return worldPoint;
    }

    private Rect GetScreenRect(RectTransform rectTransform)
    {
        Vector3[] worldCorners = new Vector3[4];
        rectTransform.GetWorldCorners(worldCorners);

        Canvas canvas = rectTransform.GetComponentInParent<Canvas>();
        Camera cam = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;

        Vector2 min = RectTransformUtility.WorldToScreenPoint(cam, worldCorners[0]);
        Vector2 max = RectTransformUtility.WorldToScreenPoint(cam, worldCorners[2]);

        return new Rect(min.x, min.y, max.x - min.x, max.y - min.y);
    }
}
