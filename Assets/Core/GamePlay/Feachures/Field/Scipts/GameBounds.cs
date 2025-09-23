using System;
using UnityEngine;

public class GameBounds : MonoBehaviour
{
    public SpriteRenderer background; // Reference to your background sprite

    public float minX, maxX, minY, maxY; // Camera boundaries
    public Bounds bounds;

    private void Awake()
    {
        // Get the world-space boundaries of the background sprite
        bounds = background.bounds;

        // Calculate the clamping boundaries for the camera's center point
        minX = bounds.min.x;
        maxX = bounds.max.x;
        minY = bounds.min.y;
        maxY = bounds.max.y;

        Linker.gameBounds = this;
    }

    public static implicit operator Bounds(GameBounds gameBounds)
    {
        return gameBounds.bounds;
    }

    private void OnDrawGizmos()
    {
        if (background != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(background.bounds.center, background.bounds.size);
        }
    }
}