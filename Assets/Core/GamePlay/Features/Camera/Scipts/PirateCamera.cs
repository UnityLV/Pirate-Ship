using Unity.Mathematics;
using UnityEngine;

//автоматич переключаться в режам дальнего виденья когда X на границе экррана
public class PirateCamera : MonoBehaviour
{
    public CameraShake cameraShake;
    public Vector2 deadZone;
    public Vector2 Offset;
    public float LerpSpeed = 5f;
    public float moveAheadDistance = 1;
    public float moveAheadBlend = 1;

    private Vector3 aheadDirection;

    private void LateUpdate()
    {
        if (player == null || Camera.main == null)
        {
            return;
        }

        Transform cameraTransform = Camera.main.transform;

        Vector2 toPlayer = player.transform.position - cameraTransform.position;
        Vector2 fromPlayer = cameraTransform.position - player.transform.position;


        // Calculate the new target position for the camera

        Vector3 targetPosition = player.transform.position + (Vector3)Offset;
        targetPosition.z = cameraTransform.position.z;


        Vector3 aheadPosition = playerRB.linearVelocity;
        aheadDirection = Vector3.Lerp(aheadDirection, aheadPosition, Time.deltaTime * moveAheadBlend);
        Vector3 aheadOffcet = aheadDirection * moveAheadDistance;

        // Рассчитываем разницу между позицией игрока и камерой (с учётом Offset)
        Vector2 delta = (Vector2)(player.transform.position + (Vector3)Offset - cameraTransform.position);

        if (Mathf.Abs(delta.x) > deadZone.x)
        {
            targetPosition.x = cameraTransform.position.x + (delta.x - Mathf.Sign(delta.x) * deadZone.x) + aheadOffcet.x;
        }
        else
        {
            targetPosition.x = cameraTransform.position.x;
        }

        if (Mathf.Abs(delta.y) > deadZone.y)
        {
            targetPosition.y = cameraTransform.position.y + (delta.y - Mathf.Sign(delta.y) * deadZone.y) + aheadOffcet.y;
        }
        else
        {
            targetPosition.y = cameraTransform.position.y;
        }


        // Interpolate the camera towards the target position
        Vector3 lerpedPosition = Vector3.Lerp(cameraTransform.position, targetPosition, Time.deltaTime * LerpSpeed);

        // Get the camera's half-size to calculate the correct clamping boundaries
        Camera cam = Camera.main;
        float camHeight = cam.orthographicSize;
        float camWidth = camHeight * cam.aspect;
        // Clamp the lerped position within the background boundaries
        lerpedPosition.x = Mathf.Clamp(lerpedPosition.x, gameBounds.minX + camWidth, gameBounds.maxX - camWidth);
        lerpedPosition.y = Mathf.Clamp(lerpedPosition.y, gameBounds.minY + camHeight, gameBounds.maxY - camHeight);

        // Apply the final position to the camera
        cameraTransform.position = lerpedPosition + (Vector3)cameraShake.GetShakeOffset();
    }

    private void OnDrawGizmos()
    {
        if (Camera.main == null || player == null)
            return;

        Transform cam = Camera.main.transform;

        // Центр зоны рассчитывается с учётом смещения Offset
        Vector3 center = player.transform.position + (Vector3)Offset;

        // Гизмо для Offset
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(player.transform.position, center);
        Gizmos.DrawSphere(center, 0.1f);


        // Для наглядности также можно показать текущую позицию камеры
        Vector3 size = new Vector3(deadZone.x * 2, deadZone.y * 2, 0);

        // Рисуем зону dead zone
        Gizmos.color = new Color(0, 1, 0, 0.3f);
        Gizmos.DrawWireCube(transform.position, size);
    }
}