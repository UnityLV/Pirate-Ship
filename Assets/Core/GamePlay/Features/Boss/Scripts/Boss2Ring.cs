using System;
using UnityEngine;

/// <summary>
/// spawns elements in a circle and spins them by rotating this object
/// </summary>
public class Boss2Ring : MonoBehaviour
{
    public float rotateSpeed;
    // read live so caller can drive it (tween, base + distance, etc.)
    public Func<float> radius;
    public Transform element;
    public int elementCount = 4;
    // angle shift in degrees
    private float offcet;
    public Transform[] spawnedElements;

    float previousRadius;
    // rotates transform; only moves elements when radius changes
    private void Update()
    {
        transform.Rotate(Vector3.forward, rotateSpeed * Time.deltaTime);
        
        
        if (radius == null || spawnedElements == null) return;
        float currentRadius = radius();
        if (Mathf.Approximately(currentRadius, previousRadius))
        {
            return;
        }
        
        previousRadius = currentRadius;
        
        for (int i = 0; i < spawnedElements.Length; i++)
        {
            if (spawnedElements[i] == null)
            {
                continue;
            }

            spawnedElements[i].localPosition = GetElementPosition(i, offcet);
        }
    }
    

    public void SpawnRing(int elements, Func<float> radius, float offcet = 0)
    {
        elementCount = elements;
        this.radius = radius;
        this.offcet = offcet;
        previousRadius = radius != null ? radius() : 0f;

        spawnedElements = new Transform[elementCount];

        for (int i = 0; i < spawnedElements.Length; i++)
        {
            spawnedElements[i] = Instantiate(element, GetElementPosition(i, offcet) + transform.position,
                Quaternion.identity, transform);
        }
    }

    // local position on circle using cached previousRadius
    private Vector3 GetElementPosition(int i, float offcet)
    {
        float angle = (((360f / elementCount) * i) + offcet) * Mathf.Deg2Rad;
        Vector3 direction = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0);
        return direction * previousRadius;
    }
}