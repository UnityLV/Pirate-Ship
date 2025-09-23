using System;
using UnityEngine;
using static Linker;

public class PirateCamera : MonoBehaviour
{
    public float deadZone = 0.1f;
    public Vector2 Offset;
    public float LerpSpeed = 5f;
    public SpriteRenderer background; // Reference to your background sprite

    private float minX, maxX, minY, maxY; // Camera boundaries

    private void Start()
    {
        // Get the world-space boundaries of the background sprite
        Bounds backgroundBounds = background.bounds;

        // Get the camera's half-size to calculate the correct clamping boundaries
        Camera cam = Linker.camera;
        float camHeight = cam.orthographicSize;
        float camWidth = camHeight * cam.aspect;

        // Calculate the clamping boundaries for the camera's center point
        minX = backgroundBounds.min.x + camWidth;
        maxX = backgroundBounds.max.x - camWidth;
        minY = backgroundBounds.min.y + camHeight;
        maxY = backgroundBounds.max.y - camHeight;
    }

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
        
        // Clamp the lerped position within the background boundaries
        lerpedPosition.x = Mathf.Clamp(lerpedPosition.x, minX, maxX);
        lerpedPosition.y = Mathf.Clamp(lerpedPosition.y, minY, maxY);

        // Apply the final position to the camera
        cameraTransform.position = lerpedPosition;
    }
}