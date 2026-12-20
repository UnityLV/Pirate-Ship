using System;
using Unity.Mathematics;
using UnityEngine;

//автоматич переключаться в режам дальнего виденья когда X на границе экррана
public class DirectCameraMovement : MonoBehaviour
{
    public float deadEdge;
    public float LerpSpeed = 5f;


    public Vector3 cameraSize;

    private bool insideScreenLastTime;
    private Vector3 lerpedAdditionalDelta;
    private Vector3 additionalDelta;
    private Vector3 originalAdditionalDelta;
    private float additionalDeltaT;
    private Vector3 lastShakeOffset;

    private void Awake()
    {
        if (Camera.main != null)
        {
            cameraSize = new Vector3(Camera.main.orthographicSize * 2f * Camera.main.aspect, Camera.main.orthographicSize * 2f, 999f);
        }
    }

    private void OnDisable()
    {
        lastShakeOffset = Vector3.zero;
    }

    private void LateUpdate()
    {
        Camera cam = Camera.main;
        if (player == null || cam == null)
        {
            return;
        }

        Transform cameraTransform = cam.transform;
        Vector3 currentBasePos = cameraTransform.position - lastShakeOffset;

        Vector3 destanationPosition = moveSystem.DestanationPosition;
        Vector3 targetPosition = destanationPosition;
        targetPosition.z = currentBasePos.z;

        float deltaTime = Time.deltaTime;

        var cameraBounds = new Bounds(currentBasePos, cameraSize - new Vector3(1, 1, 0) * deadEdge);
        bool insideScreen = cameraBounds.Contains(destanationPosition);
        bool playerInsideScreen = cameraBounds.Contains(player.position);

        if (insideScreen)
        {
            targetPosition.x = currentBasePos.x;
            targetPosition.y = currentBasePos.y;
        }

        if (insideScreen == false && insideScreenLastTime)
        {
            Vector2 fromCenterToDestanation = destanationPosition - currentBasePos;
            Vector2 fromPlayerToDestanation = moveSystem.ToDestanation;

            float jumpScale = 2f;
            originalAdditionalDelta = (playerInsideScreen ? fromPlayerToDestanation : fromCenterToDestanation) * jumpScale;
            additionalDelta = originalAdditionalDelta;
            additionalDeltaT = 0f;
        }
        else if (insideScreen && additionalDeltaT < 1f)
        {
            additionalDelta = Vector3.Lerp(additionalDelta, Vector3.zero, additionalDeltaT += deltaTime * 0.1f);
        }

        targetPosition += lerpedAdditionalDelta = Vector3.Lerp(lerpedAdditionalDelta, additionalDelta, deltaTime * 5f);
        Vector3 lerpedPosition = Vector3.Lerp(currentBasePos, targetPosition, deltaTime * LerpSpeed);

        float camHeight = cam.orthographicSize;
        float camWidth = camHeight * cam.aspect;
        float minX = gameBounds.minX + camWidth;
        float maxX = gameBounds.maxX - camWidth;
        float minY = gameBounds.minY + camHeight;
        float maxY = gameBounds.maxY - camHeight;
        lerpedPosition.x = minX <= maxX ? Mathf.Clamp(lerpedPosition.x, minX, maxX) : (gameBounds.minX + gameBounds.maxX) * 0.5f;
        lerpedPosition.y = minY <= maxY ? Mathf.Clamp(lerpedPosition.y, minY, maxY) : (gameBounds.minY + gameBounds.maxY) * 0.5f;

        cameraMoveDelta = lerpedPosition - currentBasePos;
        lastShakeOffset = cameraShake != null ? cameraShake.GetShakeOffset() : Vector3.zero;
        cameraTransform.position = lerpedPosition + lastShakeOffset;
        insideScreenLastTime = insideScreen;
    }

    private void OnDrawGizmos()
    {
        if (Camera.main == null || player == null)
            return;

        Transform cam = Camera.main.transform;

        // Центр зоны рассчитывается с учётом смещения Offset
        Vector3 center = player.transform.position;

        // Гизмо для Offset
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(player.transform.position, center);
        Gizmos.DrawSphere(center, 0.1f);
    }
}
