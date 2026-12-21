using UnityEngine;

/// <summary>
/// joystick-mode follow camera with velocity look-ahead, dead-zone and bounds clamping
/// </summary>
public class JoysticCameraMovement : MonoBehaviour
{
    public float deadZone = 0.1f;
    public Vector2 Offset;
    public float LerpSpeed = 5f;
    public float moveAheadDistance = 1;
    public float moveAheadBlend = 1;

    private Vector3 aheadDirection;
    private Vector3 lastShakeOffset;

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
        // strips last frame's shake before smoothing so shake doesn't drift the base position
        Vector3 currentBasePos = cameraTransform.position - lastShakeOffset;
        Vector3 lerpedPosition = currentBasePos;

        float deltaTime = Time.deltaTime;
        Vector3 targetPosition = new Vector3(
            player.transform.position.x + Offset.x,
            player.transform.position.y + Offset.y,
            currentBasePos.z
        );

        Vector3 aheadPosition = playerRB != null ? (Vector3)playerRB.linearVelocity : Vector3.zero;
        float aheadBlend = 1f - Mathf.Exp(-moveAheadBlend * deltaTime);
        aheadDirection = Vector3.Lerp(aheadDirection, aheadPosition, aheadBlend);
        targetPosition += aheadDirection * moveAheadDistance;

        Vector2 toTarget = (Vector2)(targetPosition - currentBasePos);
        if (Mathf.Abs(toTarget.x) >= deadZone || Mathf.Abs(toTarget.y) >= deadZone)
        {
            float moveBlend = 1f - Mathf.Exp(-LerpSpeed * deltaTime);
            lerpedPosition = Vector3.Lerp(currentBasePos, targetPosition, moveBlend);

            float camHeight = cam.orthographicSize;
            float camWidth = camHeight * cam.aspect;
            float minX = gameBounds.minX + camWidth;
            float maxX = gameBounds.maxX - camWidth;
            float minY = gameBounds.minY + camHeight;
            float maxY = gameBounds.maxY - camHeight;
            lerpedPosition.x = minX <= maxX ? Mathf.Clamp(lerpedPosition.x, minX, maxX) : (gameBounds.minX + gameBounds.maxX) * 0.5f;
            lerpedPosition.y = minY <= maxY ? Mathf.Clamp(lerpedPosition.y, minY, maxY) : (gameBounds.minY + gameBounds.maxY) * 0.5f;
        }

        cameraMoveDelta = lerpedPosition - currentBasePos;
        lastShakeOffset = cameraShake != null ? cameraShake.GetShakeOffset() : Vector3.zero;
        cameraTransform.position = lerpedPosition + lastShakeOffset;
    }
}