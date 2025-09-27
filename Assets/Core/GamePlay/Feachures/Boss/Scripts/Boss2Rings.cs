using System;
using UnityEngine;

public class Boss2Rings : MonoBehaviour
{
    public int elements = 8;
    public float radius;
    public float ringDistance;
    public float ringOffcet;

    public Boss2Ring ring1;
    public Boss2Ring ring2;

    public void Activate()
    {
        ring1.SpawnRing(elements, () => radius);
        ring2.SpawnRing(elements, () => radius + ringDistance,ringOffcet);
    }
}