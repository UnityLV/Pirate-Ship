using System;
using DG.Tweening;
using NaughtyAttributes;
using UnityEngine;

/// <summary>
/// zooms and shifts the camera so the player ship fills the playerBorder UI rect
/// </summary>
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
        if (Camera.main != null)
        {
            defaultOrthoSize = Camera.main.orthographicSize;
        }
    }

    private void OnDisable()
    {
        sizeTween?.Kill();
        positionTween?.Kill();
    }

    [Button]
    public void Focus(bool on)
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            return;
        }

        sizeTween?.Kill();
        positionTween?.Kill();

        float zoomTime = 0.4f;
        if (on)
        {
            defaultCameraPosition = cam.transform.position;

            float orthoSize = CalculateOrthoSize(cam);
            Vector3 desiredCameraPosition = CalculateCameraPosition(cam, orthoSize);

            sizeTween = cam.DOOrthoSize(orthoSize, zoomTime);
            positionTween = cam.transform.DOMove(desiredCameraPosition, zoomTime);
        }
        else
        {
            sizeTween = cam.DOOrthoSize(defaultOrthoSize, zoomTime);
            positionTween = cam.transform.DOMove(defaultCameraPosition, zoomTime);
        }
    }

    private float CalculateOrthoSize(Camera cam)
    {
        if (playerBorder == null || playerShipWorldUnitsWidth <= 0f)
        {
            return cam.orthographicSize;
        }

        float currentPixelsPerUnit = Screen.height / (cam.orthographicSize * 2f);
        float playerCurrentScreenSize = playerShipWorldUnitsWidth * currentPixelsPerUnit;
        float desiredScreenSize = playerBorder.rect.width;
        if (desiredScreenSize <= 0.001f || playerCurrentScreenSize <= 0.001f)
        {
            return cam.orthographicSize;
        }

        float scale = desiredScreenSize / playerCurrentScreenSize;
        return cam.orthographicSize / scale;
    }

    private Vector3 CalculateCameraPosition(Camera cam, float newOrthoSize)
    {
        Vector3 current = cam.transform.position;
        if (playerBorder == null || player == null) return current;

        Vector3 screenPlayerTarget = GetScreenRect(playerBorder).center;
        Vector3 worldPlayerTarget = ScreenToWorldPointOrtho(cam, screenPlayerTarget, newOrthoSize);

        Vector2 diff = (Vector2)player.position - (Vector2)worldPlayerTarget;
        return current + (Vector3)diff;
    }

    private Vector3 ScreenToWorldPointOrtho(Camera cam, Vector3 screenPoint, float orthoSize)
    {
        float worldScreenHeight = orthoSize * 2f;
        float worldScreenWidth = worldScreenHeight * cam.aspect;

        float normalizedX = (screenPoint.x / Screen.width) - 0.5f;
        float normalizedY = (screenPoint.y / Screen.height) - 0.5f;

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
        Camera cam = (canvas == null || canvas.renderMode == RenderMode.ScreenSpaceOverlay) ? null : canvas.worldCamera;

        Vector2 min = RectTransformUtility.WorldToScreenPoint(cam, worldCorners[0]);
        Vector2 max = RectTransformUtility.WorldToScreenPoint(cam, worldCorners[2]);

        return new Rect(min.x, min.y, max.x - min.x, max.y - min.y);
    }
}
