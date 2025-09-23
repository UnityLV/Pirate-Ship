using System;
using UnityEngine;
using static Linker;

public class PirateCamera : MonoBehaviour
{
    public float deadZone = 0.1f;
    public Vector2 Offset;
    public float LerpSpeed = 5f;

    private void LateUpdate()
    {
        if (player == null || Linker.camera == null)
        {
            return;
        }

        Transform cameraTransform = Linker.camera.transform;
        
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

        // Interpolate the camera towards the target position
        Vector3 lerpedPosition = Vector3.Lerp(cameraTransform.position, targetPosition, Time.deltaTime * LerpSpeed);
        
        // Get the camera's half-size to calculate the correct clamping boundaries
        Camera cam = Linker.camera;
        float camHeight = cam.orthographicSize;
        float camWidth = camHeight * cam.aspect;
        // Clamp the lerped position within the background boundaries
        lerpedPosition.x = Mathf.Clamp(lerpedPosition.x, gameBounds.minX + camWidth, gameBounds.maxX - camWidth);
        lerpedPosition.y = Mathf.Clamp(lerpedPosition.y, gameBounds.minY + camHeight, gameBounds.maxY - camHeight);

        // Apply the final position to the camera
        cameraTransform.position = lerpedPosition;
    }
}