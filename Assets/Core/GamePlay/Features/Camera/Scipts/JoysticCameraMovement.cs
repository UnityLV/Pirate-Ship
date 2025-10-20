using UnityEngine;

public class JoysticCameraMovement : MonoBehaviour
{
    public float deadZone = 0.1f;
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
        if (Mathf.Abs(toPlayer.x) < deadZone && Mathf.Abs(toPlayer.y) < deadZone)
        {
            return;
        }

        // Calculate the new target position for the camera
        Vector3 targetPosition = new Vector3(
            player.transform.position.x + Offset.x,
            player.transform.position.y + Offset.y,
            cameraTransform.position.z
        );

        Vector3 aheadPosition = playerRB.linearVelocity;
        aheadDirection = Vector3.Lerp(aheadDirection, aheadPosition, Time.deltaTime * moveAheadBlend);
        targetPosition += aheadDirection * moveAheadDistance;

        // Interpolate the camera towards the target position
        Vector3 lerpedPosition = Vector3.Lerp(cameraTransform.position, targetPosition, Time.deltaTime * LerpSpeed);

        // Get the camera's half-size to calculate the correct clamping boundaries
        Camera cam = Camera.main;
        float camHeight = cam.orthographicSize;
        float camWidth = camHeight * cam.aspect;
        // Clamp the lerped position within the background boundaries
        lerpedPosition.x = Mathf.Clamp(lerpedPosition.x, gameBounds.minX + camWidth, gameBounds.maxX - camWidth);
        lerpedPosition.y = Mathf.Clamp(lerpedPosition.y, gameBounds.minY + camHeight, gameBounds.maxY - camHeight);

        cameraMoveDelta = lerpedPosition - cameraTransform.position;
        // Apply the final position to the camera
        cameraTransform.position = lerpedPosition + (Vector3)cameraShake.GetShakeOffset();
    }
}